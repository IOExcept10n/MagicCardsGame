using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Characters.Combat
{
    interface IDestructible
    {
        void ApplyDamage(DamageContext damage);
    }
}
