using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors
{
    public abstract class DialogContextAccessor<TKey, TValue> : IDialogContextAccessor<TKey, TValue>
    {
        public virtual TValue Get(IDialogContext context, TKey key) => context.GetValue<TValue>(GetLabel(key));

        public abstract string GetLabel(TKey key);

        public virtual void Set(IDialogContext context, TKey key, TValue value) => context.SetValue(GetLabel(key), value);

        public virtual bool TryGet(IDialogContext context, TKey key, out TValue value) => context.TryGetValue(GetLabel(key), out value);
    }
}
