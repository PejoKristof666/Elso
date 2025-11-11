using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using elsoo;

namespace elsoo
{
    public class CharacterModel
    {
        private int _str;
        private int _dex;
        private int _con;
        private int _int;
        private int _wis;
        private int _cha;
        private string _img;

        private string[] images = { "character1.jpg", "character2.jpg", "character3.jpg" };

        private Random _rand;

        public event EventHandler<CharacterEventArgs> NewCharacterEvent;
        public CharacterModel()
        {
            _rand = new Random();
            _str = _dex = _con = _int = _wis = _cha = 0;
            _img = "character1.jpg";
        }

        public void CreateNewCharacter()
        {
            _str = _rand.Next(0, 101);
            _dex = _rand.Next(0, 101);
            _con = _rand.Next(0, 101);
            _int = _rand.Next(0, 101);
            _wis = _rand.Next(0, 101);
            _cha = _rand.Next(0, 101);

            _img = images[_rand.Next(0, images.Length)];
            //_img = "character" + _rand.Next(1, 4) + ".jpg";

            OnNewCharacter();
        }

        public void OnNewCharacter()
        {
            NewCharacterEvent.Invoke(this, new CharacterEventArgs(_str, _dex, _con, _int, _wis, _cha, _img));
        }

        public void SetAttr(int attr, int value)
        {
            if (value >= 0 && value <= 100)
            {
                switch (attr)
                {
                    case 0: _str = value; break;
                    case 1: _dex = value; break;
                    case 2: _con = value; break;
                    case 3: _int = value; break;
                    case 4: _wis = value; break;
                    case 5: _cha = value; break;
                }
            }
        }
        public void SetImg(string img)
        {
            if (img != null)
            {
                _img = img;
            }
        }
    }
}
