
using Elso.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using elsoo;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media.Imaging;
using System.IO;
using Avalonia.Platform;

namespace elsoo
{
    public class CharacterViewModel : ViewModelBase
    {
        private CharacterModel _characterModel;
        private int _str;
        private int _dex;
        private int _con;
        private int _int;
        private int _wis;
        private int _cha;
        private string _img;

        public int Str
        {
            get { return _str; }
            set
            {
                if (_str != value)
                {
                    _str = value;
                    _characterModel.SetAttr(0, value);
                    OnPropertyChanged(nameof(Str));
                }
            }
        }
        public int Dex
        {
            get { return _dex; }
            set
            {
                if (_dex != value)
                {
                    _dex = value;
                    _characterModel.SetAttr(1, value);
                    OnPropertyChanged(nameof(Dex));
                }
            }
        }
        public int Con
        {
            get { return _con; }
            set
            {
                if (_con != value)
                {
                    _con = value;
                    _characterModel.SetAttr(2, value);
                    OnPropertyChanged(nameof(Con));
                }
            }
        }
        public int Int
        {
            get { return _int; }
            set
            {
                if (_int != value)
                {
                    _int = value;
                    _characterModel.SetAttr(3, value);
                    OnPropertyChanged(nameof(Int));
                }
            }
        }
        public int Wis
        {
            get { return _wis; }
            set
            {
                if (_wis != value)
                {
                    _wis = value;
                    _characterModel.SetAttr(4, value);
                    OnPropertyChanged(nameof(Wis));
                }
            }
        }
        public int Cha
        {
            get { return _cha; }
            set
            {
                if (_cha != value)
                {
                    _cha = value;
                    _characterModel.SetAttr(5, value);
                    OnPropertyChanged(nameof(Cha));
                }
            }
        }
        
        public Bitmap Img
        {
            get
            {
                Uri uri = new Uri("avares://Elso/Assets/" + _img);
                using Stream stream = AssetLoader.Open(uri);
                return new Bitmap(stream);
            }
        }

        public RelayCommand NewCharacterCommand { get; private set; }
        public RelayCommand<string> ChooseImageCommand { get; private set; }
        public CharacterViewModel(CharacterModel model)
        {
            _characterModel = model;
            _str = _dex = _con = _int = _wis = _cha = 0;
            _img = "character1.jpg";
            _characterModel.NewCharacterEvent += NewCharacter;
            ChooseImageCommand = new RelayCommand<string>(ChooseImage);
            NewCharacterCommand = new RelayCommand(_characterModel.CreateNewCharacter);
        }

        private void NewCharacter(object? sender, CharacterEventArgs e)
        {
            Str = e.Str;
            Dex = e.Dex;
            Con = e.Con;
            Int = e.Int;
            Wis = e.Wis;
            Cha = e.Cha;
            _img = e.Img;
            OnPropertyChanged(nameof(Img));
        }

        private void ChooseImage(string? p)
        {
            switch (p)
            {
                case "1": _img = "character1.jpg"; break;
                case "2": _img = "character2.jpg"; break;
                case "3": _img = "character3.jpg"; break;
                default: _img = "character1.jpg"; break;
            }
            OnPropertyChanged(nameof(Img));
        }
    }
}
