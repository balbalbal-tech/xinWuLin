using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum NativeLoginPhase { Created, AwaitingLogin, ChoosingCharacter, AwaitingCharacter, CharacterAccepted, Failed, Retired }
public enum NativeLoginAction { RequestCharacterList, RequestRememberedCharacter, RetryAccountLogin, ShowLoginError, CharacterAccepted, ShowCharacterError }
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
    public long ConnectionGeneration { get; }
    public NativeLoginPhase Phase { get; private set; } = NativeLoginPhase.Created;
    public uint SelectedCharacter { get; private set; }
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

    /// <summary>Caller must have completed the original DB/bootstrap prerequisites.</summary>
    public Packet BeginAfterBootstrap(long generation)
    {
        Require(generation, NativeLoginPhase.Created);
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
        Phase = NativeLoginPhase.ChoosingCharacter;
        return new(NativeLoginAction.RequestCharacterList, 0, null, MobileWorldCodec.EncodeCharacterListRequest());
    }

    public Packet ChooseCharacter(long generation, uint character)
    {
        Require(generation, NativeLoginPhase.ChoosingCharacter);
        if (character == 0) throw new ArgumentOutOfRangeException(nameof(character));
        // This request is not authorization; the server must still verify ownership.
        var packet = MobileWorldCodec.EncodeCharacterLogin(character);
        SelectedCharacter = character;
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
        // NEW per-connection isolation. Any authorized reconnect handoff must take
        // a defensive snapshot before retirement and create a new owner.
        if (_login.Token is { } token) Array.Clear(token);
    }
}
