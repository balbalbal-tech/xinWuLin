using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum NativeLoginPhase { Created, AwaitingLogin, AwaitingCharacterList, ChoosingCharacter, AwaitingCharacter, CharacterAccepted, Failed, Retired }
public enum NativeHelloAction { Continue, ProtocolUnsupportedClose }
public sealed record NativeHelloDecision(NativeHelloAction Action, int Error);
public enum NativeLoginAction { RequestCharacterList, RequestRememberedCharacter, RetryAccountLogin, ShowLoginError, CharacterAccepted, ShowCharacterError }
public sealed record NativeCharacterOption(uint PlayerId, string? Nickname, uint CharTypeId, uint CreateConfigId,
    byte Career, byte Gender, long Experience, uint Level, uint VipLevel, long CreateTime,
    long LastOnlineTime, string? EffectItems, uint LastMapId)
{
    public ObjGuid Guid => ObjGuid.Create(PlayerId, 11);
}
public sealed class NativeCharacterList
{
    internal NativeCharacterList(IReadOnlyList<NativeCharacterOption> options) { Options = options; }
    public IReadOnlyList<NativeCharacterOption> Options { get; }
}
public sealed record NativeLoginDecision(NativeLoginAction Action, int Error, string? ErrorText, Packet? Command);

/// <summary>
/// Optional native-login state only; does not authenticate credentials or send packets.
/// The caller must supply an already authorized native account session, never a JSON
/// account-name/token substitution. All calls are serialized by the connection owner.
/// </summary>
public sealed class New_NativeLoginOwner
{
    private readonly MmorpgLogin _login;
    private readonly uint _rememberedCharacter;
    private byte[]? _reconnectToken;
    private bool _helloSent, _helloReceived;
    public long ConnectionGeneration { get; }
    public NativeLoginPhase Phase { get; private set; } = NativeLoginPhase.Created;
    public uint SelectedCharacter { get; private set; }
    public NativeCharacterList? CharacterList { get; private set; }
    public byte[]? ReconnectToken => _reconnectToken?.ToArray();

    public New_NativeLoginOwner(long connectionGeneration, MmorpgLogin authorizedNativeSession, uint rememberedCharacter = 0)
    {
        ArgumentNullException.ThrowIfNull(authorizedNativeSession);
        if (connectionGeneration <= 0 || authorizedNativeSession.AccountId == 0 ||
            authorizedNativeSession.Token is not { Length: > 0 } || string.IsNullOrEmpty(authorizedNativeSession.AccountSession))
            throw new ArgumentException("A connection generation and authorized native account ID, token and account session are required.");
        ConnectionGeneration = connectionGeneration;
        _login = authorizedNativeSession with { Token = authorizedNativeSession.Token.ToArray() };
        _rememberedCharacter = rememberedCharacter;
    }

    private void Require(long generation, NativeLoginPhase phase)
    {
        if (generation != ConnectionGeneration || Phase != phase)
            throw new InvalidOperationException("native_login_connection_or_phase");
    }

    /// <summary>Called once for this connected transport; original version is I32 one.</summary>
    public Packet BeginHello(long generation)
    {
        Require(generation, NativeLoginPhase.Created);
        if (_helloSent) throw new InvalidOperationException("native_hello_already_sent");
        var packet = MobileWorldCodec.EncodeHello(1);
        _helloSent = true;
        return packet;
    }

    public NativeHelloDecision AcceptHelloResult(long generation, Packet packet)
    {
        if (generation != ConnectionGeneration || !_helloSent || _helloReceived || Phase == NativeLoginPhase.Retired)
            throw new InvalidOperationException("native_hello_connection_or_phase");
        int error = MobileWorldCodec.DecodeHelloResponse(packet);
        _helloReceived = true;
        if (error != 0)
        {
            Phase = NativeLoginPhase.Failed;
            CharacterList = null;
            SelectedCharacter = 0;
            _reconnectToken = null;
            return new(NativeHelloAction.ProtocolUnsupportedClose, error);
        }
        // Original successful2 does not unlock22. Real DB completion does.
        return new(NativeHelloAction.Continue, 0);
    }

    /// <summary>Caller must have completed the original DB/bootstrap prerequisites.</summary>
    public Packet BeginAfterBootstrap(long generation)
    {
        Require(generation, NativeLoginPhase.Created);
        if (!_helloSent) throw new InvalidOperationException("native_hello_not_sent");
        var packet = MobileWorldCodec.EncodeMmorpgLogin(_login);
        Phase = NativeLoginPhase.AwaitingLogin;
        return packet;
    }

    public NativeLoginDecision AcceptLoginResult(long generation, Packet packet)
    {
        Require(generation, NativeLoginPhase.AwaitingLogin);
        var result = MobileWorldCodec.DecodeMmorpgLoginResponse(packet);
        // Original HandleMmorpgLoginResp calls OnLogin BEFORE testing its error.
        _reconnectToken = result.ReconnectToken?.ToArray();
        if (result.Error != 0)
        {
            Phase = NativeLoginPhase.Failed;
            return new(result.Error == 16777319 ? NativeLoginAction.RetryAccountLogin : NativeLoginAction.ShowLoginError,
                result.Error, result.ErrorText, null);
        }
        if (_rememberedCharacter != 0)
        {
            SelectedCharacter = _rememberedCharacter;
            Phase = NativeLoginPhase.AwaitingCharacter;
            return new(NativeLoginAction.RequestRememberedCharacter, 0, null, MobileWorldCodec.EncodeCharacterLogin(_rememberedCharacter));
        }
        Phase = NativeLoginPhase.AwaitingCharacterList;
        return new(NativeLoginAction.RequestCharacterList, 0, null, MobileWorldCodec.EncodeCharacterListRequest());
    }

    public NativeCharacterList AcceptCharacterList(long generation, Packet packet)
    {
        if (generation != ConnectionGeneration || Phase is not (NativeLoginPhase.AwaitingCharacterList or NativeLoginPhase.ChoosingCharacter))
            throw new InvalidOperationException("native_character_list_connection_or_phase");
        var decoded = MobileWorldCodec.DecodeCharacterList(packet);
        var options = decoded.Select(p => new NativeCharacterOption(p.PlayerId, p.Nickname, p.CharTypeId,
            p.CreateConfigId, p.Career, p.Gender, p.Experience, p.Level, p.VipLevel, p.CreateTime,
            p.LastOnlineTime, p.EffectItems, p.LastMapId)).ToArray();
        if (options.Any(p => p.PlayerId == 0) || options.Select(p => p.PlayerId).Distinct().Count() != options.Length)
            throw new ProtocolException("native_character_list_identity");
        // Decode and validate completely before replacing the current view.
        CharacterList = new NativeCharacterList(Array.AsReadOnly(options));
        Phase = NativeLoginPhase.ChoosingCharacter;
        return CharacterList;
    }

    public Packet ChooseCharacter(long generation, NativeCharacterList expectedList, NativeCharacterOption option)
    {
        Require(generation, NativeLoginPhase.ChoosingCharacter);
        if (!ReferenceEquals(CharacterList, expectedList) || option is null ||
            !expectedList.Options.Any(item => ReferenceEquals(item, option)))
            throw new InvalidOperationException("native_character_option_stale");
        // Original selection sends the UID from this list's Type11 GUID.
        // This request is not authorization; the server still verifies ownership.
        var packet = MobileWorldCodec.EncodeCharacterLogin(option.Guid.Uid);
        SelectedCharacter = option.PlayerId;
        Phase = NativeLoginPhase.AwaitingCharacter;
        return packet;
    }

    public NativeLoginDecision AcceptCharacterResultWithoutArguments(long generation, Packet packet)
    {
        Require(generation, NativeLoginPhase.AwaitingCharacter);
        int error = MobileWorldCodec.DecodeCharacterLoginResultWithoutArguments(packet);
        Phase = error == 0 ? NativeLoginPhase.CharacterAccepted : NativeLoginPhase.Failed;
        return new(error == 0 ? NativeLoginAction.CharacterAccepted : NativeLoginAction.ShowCharacterError, error, null, null);
    }

    public void Retire()
    {
        Phase = NativeLoginPhase.Retired;
        _reconnectToken = null;
        SelectedCharacter = 0;
        CharacterList = null;
        // NEW per-connection isolation. Any authorized reconnect handoff must take
        // a defensive snapshot before retirement and create a new owner.
        if (_login.Token is { } token) Array.Clear(token);
    }
}
