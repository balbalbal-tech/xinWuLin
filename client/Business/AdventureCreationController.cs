using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal bool AdventureProbeEnabled { get; init; }
    private AdventureCreationCatalog? _adventureCatalog;
    private string? _pendingAdventureCatalog, _pendingAdventureCreate;
    private long _adventureCreationEpoch;
    private string _adventureAccount = "";
    private CreationIntent? _adventureCreationIntent;
    private sealed record CreationIntent(string Account, string Name, uint Appearance, string Gender, string Policy, int Version, string Id);
    private long _pendingAdventureCreationEpoch;
    private static bool IsAdventureCreationOpcode(ushort opcode) => opcode is AdventureOp.CreationCatalogRequest or AdventureOp.Create;

    private void InitializeAdventure()
    {
        InitializeAdventureMovement();
        _ui.AdventureCreateRequested += CreateAdventureCharacter;
        _ui.AdventureCreationCancelled += CancelAdventureCreation;
        _ui.OrdinaryRestCreationRetryRequested += RetryOrdinaryRestCreation;
        _ui.Quest293CreationRetryRequested += RetryQuest293Creation;
        _ui.HeadgearFocusCreationRetryRequested += RetryHeadgearFocusCreation;
    }
    private void RetireAdventure()
    {
        RetireAdventureMovement(); RetireAdventureCreation();
    }
    private void RetireAdventureCreation()
    {
        RetireOrdinaryRestCreation();RetireQuest293Creation();RetireHeadgearFocusCreation();
        _adventureCreationEpoch++;
        if (_pendingAdventureCatalog is { } catalog) _pending.Remove(catalog);
        if (_pendingAdventureCreate is { } create) _pending.Remove(create);
        _pendingAdventureCatalog = _pendingAdventureCreate = null; _adventureCatalog = null;
        _ui?.ResetAdventureCreation();
    }
    private void AdventureAuthenticated(string account)
    {
        _adventureAccount = account; _ui.BeginAdventureAccount();
        if (!WantedEnvelopeProbeOnly || AdventureProbeEnabled) RequestAdventureCatalog();
    }
    private void RequestAdventureCatalog()
    {
        if (!_authenticated || _selected != 0 || _leaving || _pendingAdventureCatalog is not null || _pendingAdventureCreate is not null) return;
        Send(AdventureOp.CreationCatalogRequest, new EmptyRequest());
    }
    private bool CanSendAdventureCreation(ushort opcode) => _authenticated && !_leaving && _selected == 0 &&
        (opcode == AdventureOp.CreationCatalogRequest ? _pendingAdventureCatalog is null && _pendingAdventureCreate is null :
            _pendingAdventureCreate is null && _adventureCatalog is { Enabled: true, CanCreate: true });
    private void TrackAdventureCreationRequest(string id, ushort opcode)
    {
        if (!IsAdventureCreationOpcode(opcode)) return;
        if (opcode == AdventureOp.CreationCatalogRequest) _pendingAdventureCatalog = id;
        else _pendingAdventureCreate = id;
        _pendingAdventureCreationEpoch = _adventureCreationEpoch; _ui.SetAdventureCreationBusy(true);
    }
    private void CreateAdventureCharacter(string name, uint appearance, string gender)
    {
        if(_headgearFocusCreation.Blocked){RefreshHeadgearFocusCreationUi();return;}
        if(_restCreationAttempt.Blocked){RefreshRestCreationUi();return;}
        if(_quest293Creation.Blocked){_ui.SetStatus("上次293创建结果未确认，请核对同一请求。",true);return;}
        if(_ui.HeadgearFocusCreationSelected){CreateHeadgearFocusCharacter(name,appearance,gender);return;}
        if(_ui.Quest293CreationSelected){CreateQuest293Character(name,appearance,gender);return;}
        if(_ui.OrdinaryRestCreationSelected){CreateOrdinaryRestCharacter(name,appearance,gender);return;}
        name = name.Trim();
        if (!CanSendAdventureCreation(AdventureOp.Create) || _adventureCatalog is not { } catalog ||
            !catalog.Choices.Any(c => c.AppearanceId == appearance && c.Gender == gender) || name.Length is < 2 or > 16) return;
        var choice = catalog.Choices.Single(c => c.AppearanceId == appearance && c.Gender == gender);
        var policy = AdventureEnvelope.ChoicePolicy(catalog, choice);
        var old = _adventureCreationIntent;
        if (old is null || old.Account != _adventureAccount || old.Name != name || old.Appearance != appearance || old.Gender != gender || old.Policy != policy.Id || old.Version != policy.Version)
            _adventureCreationIntent = new(_adventureAccount, name, appearance, gender, policy.Id, policy.Version, Guid.NewGuid().ToString("N"));
        var intent = _adventureCreationIntent!;
        Send(AdventureOp.Create, new AdventureCreateRequest { CreationId = intent.Id, Name = intent.Name, AppearanceId = intent.Appearance,
            Gender = intent.Gender, PolicyId = intent.Policy, PolicyVersion = intent.Version });
    }
    private void CancelAdventureCreation()
    {
        // A create already accepted by the server may survive the UI cancellation.
        // Retire its response and ask for the actual list instead of undoing it.
        RetireAdventureCreation();
        if (_authenticated && !_leaving && _selected == 0) { Send(Op.CharacterList, new EmptyRequest()); RequestAdventureCatalog(); }
    }
    private void HandleAdventureCatalog(Packet packet)
    {
        if (!AdventureEnvelope.TryCatalog(packet, out var catalog) || !_authenticated || _selected != 0 || _leaving ||
            catalog.RequestId != _pendingAdventureCatalog || _pendingAdventureCreationEpoch != _adventureCreationEpoch ||
            !Match(catalog.RequestId, AdventureOp.CreationCatalogRequest, out var pending) || pending.Character != 0) return;
        _pending.Remove(catalog.RequestId); _pendingAdventureCatalog = null; _adventureCatalog = catalog;
        _ui.SetAdventureCreationCatalog(catalog);
    }
    private void HandleAdventureCreateResult(Packet packet)
    {
        if (!AdventureEnvelope.TryCreate(packet, out var result)) return;
        if(result.RequestOpcode==OrdinaryRestOp.CreateCharacter){HandleOrdinaryRestCreationResult(result);return;}
        if (!_authenticated || _selected != 0 || _leaving ||
            result.RequestId != _pendingAdventureCreate || _pendingAdventureCreationEpoch != _adventureCreationEpoch ||
            !Match(result.RequestId, AdventureOp.Create, out var pending) || pending.Character != 0) return;
        if (result.Accepted && (!result.Saved || result.CharacterId == 0 || !result.Characters.Any(c => c.Id == result.CharacterId))) return;
        _pending.Remove(result.RequestId); _pendingAdventureCreate = null; _ui.SetAdventureCreationBusy(false);
        if (!result.Accepted) { _ui.SetStatus("创建未完成：" + result.Code, true); return; }
        _adventureCreationIntent = null;
        _ui.ShowCharacters(result.Characters, _adventureAccount);
        _ui.SelectAdventureCreatedCharacter(result.CharacterId); RequestAdventureCatalog();
    }
    private void AdventureActionFailure(ActionResult result)
    {
        AdventureMovementActionFailure(result); AdventureWorldActionFailure(result);
        if(result.RequestOpcode==OrdinaryRestOp.CreateCharacter){OrdinaryRestCreationFailure(result);return;}
        if (!IsAdventureCreationOpcode(result.RequestOpcode) || _pendingAdventureCreationEpoch != _adventureCreationEpoch ||
            result.RequestId != (result.RequestOpcode == AdventureOp.Create ? _pendingAdventureCreate : _pendingAdventureCatalog)) return;
        if (result.RequestOpcode == AdventureOp.Create) _pendingAdventureCreate = null; else _pendingAdventureCatalog = null;
        _ui.SetAdventureCreationBusy(false); _ui.SetStatus("创建入口暂不可用：" + result.Error, true);
    }
}
