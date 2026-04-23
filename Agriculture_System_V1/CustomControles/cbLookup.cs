using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Agriculture_System_V1.CustomControles
{
    internal class cbLookup<T> : ComboBox
    {
        private List<T> _data = new();
        private List<ItemWrapper> _wrappedData = new();

        private Func<IEnumerable<T>>? _loadFunc;
        private Func<T, string>? _displaySelector;
        private Func<T, object>? _valueSelector;

        private T? _placeholder;

        public cbLookup()
        {
            this.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public void Configure(
            Func<IEnumerable<T>> loadFunc,
            Func<T, string> displaySelector,
            Func<T, object> valueSelector,
            bool includePlaceholder = true)
        {
            _loadFunc = loadFunc;
            _displaySelector = displaySelector;
            _valueSelector = valueSelector;

            LoadData(includePlaceholder);
        }

        public void SetPlaceholder(T placeholder)
        {
            _placeholder = placeholder;
        }

        public void LoadData(bool includePlaceholder = true)
        {
            if (_loadFunc == null)
                return;

            _data = _loadFunc().ToList();

            if (includePlaceholder && _placeholder != null)
                _data.Insert(0, _placeholder);

            BindData();
        }

        private void BindData()
        {
            if (_displaySelector == null || _valueSelector == null)
                return;

            _wrappedData = _data.Select(x => new ItemWrapper
            {
                Item = x,
                Display = _displaySelector(x),
                Value = _valueSelector(x)
            }).ToList();

            this.DataSource = null;
            this.DataSource = _wrappedData;

            this.DisplayMember = nameof(ItemWrapper.Display);
            this.ValueMember = nameof(ItemWrapper.Value);
        }

        private class ItemWrapper
        {
            public T Item { get; set; } = default!;
            public string Display { get; set; } = string.Empty;
            public object Value { get; set; } = default!;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public T? SelectedItemTyped
        {
            get => (SelectedItem as ItemWrapper).Item;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedValueTyped
        {
            get => SelectedValue;
            set => SelectedValue = value;
        }

        public void SelectByValue(object value)
        {
            SelectedValue = value;
        }
    }
}
