using System;
using System.Collections.Generic;
using System.Text;

namespace Core
{
    public class Inventory
    {
        int _slotsFilled = 0;
        private ItemsEnum[] _itemsList = new ItemsEnum[10];

        public void AddItem(ItemsEnum item)
        {
            if (_slotsFilled < _itemsList.Length)
            {
                _itemsList[_slotsFilled] = item;
                _slotsFilled++;
            }
        }

        public bool RemoveItem(int index)
        {
            if (index < 0 || index >= _slotsFilled)
                return false;

            for (int i = index; i < _slotsFilled - 1; i++)
            {
                _itemsList[i] = _itemsList[i + 1];
            }

            _slotsFilled--;
            _itemsList[_slotsFilled] = ItemsEnum.None;

            return true;
        }

        public ItemsEnum ReadItem(int index) => _itemsList[index];

    }
}
