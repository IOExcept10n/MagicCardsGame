using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors
{
    public interface IDialogContextAccessor<TKey, TValue>
    {
        bool TryGet(IDialogContext context, TKey key, out TValue value);

        TValue Get(IDialogContext context, TKey key);
        
        void Set(IDialogContext context, TKey key, TValue value);
    }
}
