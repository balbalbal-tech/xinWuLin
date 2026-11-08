namespace Jianxia2.SourceComponents;
public sealed partial class ActivationRecord
{
    private bool captureStarted,captureCompleted;
    private object? capturedSource;
    public bool SourceCaptureFaulted {get;private set;}
    // Reached70f49c after item copy/skill write. Stops BEFORE source+D2 at70f511.
    // Returned source is needed by the remaining original initialization, not discarded.
    public object? CaptureSourceReached70f49c(int sourceArgument30,int argument40,Func<int,object?> lookup4bb42e,Func<object,int> readIdentity4b9eca)
    {
        if(Owned||captureStarted)throw new InvalidOperationException("NEW unpublished, non-replayed source capture required.");
        ArgumentNullException.ThrowIfNull(lookup4bb42e);ArgumentNullException.ThrowIfNull(readIdentity4b9eca);
        captureStarted=true;sourceIndex28=0;identity24=0;argument38=argument40;
        try
        {
            if(sourceArgument30<=0){captureCompleted=true;return null;}
            object? source=lookup4bb42e(sourceArgument30);
            if(source is null){captureCompleted=true;return null;}
            sourceIndex28=sourceArgument30; // original store precedes identity getter
            identity24=readIdentity4b9eca(source);
            capturedSource=source;captureCompleted=true;return source;
        }
        catch{SourceCaptureFaulted=true;throw;}
    }
}
