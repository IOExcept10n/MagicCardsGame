using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    interface IDestructible
    {
        void ApplyDamage(DamageContext damage);
    }
}
