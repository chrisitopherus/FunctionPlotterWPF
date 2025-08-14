//-----------------------------------------------------------------------
// <copyright file="CustomColorPickerVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CustomColorPickerVM class which represents view model of the color picker.
// </summary>
//-----------------------------------------------------------------------

namespace UtilityControls.ColorPicker
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Media;

    /// <summary>
    /// Defines the <see cref="CustomColorPickerVM" /> which represents view model of the color picker.
    /// </summary>
    public class CustomColorPickerVM : INotifyPropertyChanged
    {
        /// <summary>
        /// Defines the red component of the color.
        /// </summary>
        private byte r;

        /// <summary>
        /// Defines the green component of the color.
        /// </summary>
        private byte g;

        /// <summary>
        /// Defines the blue component of the color.
        /// </summary>
        private byte b;

        /// <summary>
        /// Defines the preview  color.
        /// </summary>
        private SolidColorBrush previewColor;

        /// <summary>
        /// Is fired if a property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets the preview color.
        /// </summary>
        /// <value>The preview color.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the preview color is null.
        /// </exception>
        public SolidColorBrush PreviewColor
        {
            get
            {
                return this.previewColor;
            }

            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(this.PreviewColor), "The specified value must not be null.");
                }

                this.previewColor = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the red component.
        /// </summary>
        /// <value>The red component.</value>
        public byte R
        {
            get
            {
                return this.r;
            }

            set
            {
                this.r = value;
                this.UpdatePreview();
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the green component.
        /// </summary>
        /// <value>The green component.</value>
        public byte G
        {
            get
            {
                return this.g;
            }

            set
            {
                this.g = value;
                this.UpdatePreview();
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the blue component.
        /// </summary>
        /// <value>The blue component.</value>
        public byte B
        {
            get
            {
                return this.b;
            }

            set
            {
                this.b = value;
                this.UpdatePreview();
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Updates the preview.
        /// </summary>
        /// <param name="brush">The brush.</param>
        public void UpdatePreview(SolidColorBrush brush)
        {
            if (brush == null)
            {
                return;
            }

            var color = brush.Color;
            this.R = color.R;
            this.G = color.G;
            this.B = color.B;
        }

        /// <summary>
        /// Fires the <see cref="PropertyChanged"/> event, which should be fired if a property changed.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <exception cref="ArgumentException">
        /// Is raised if the property name is null.
        /// </exception>
        protected virtual void FireOnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (propertyName == null)
            {
                throw new ArgumentNullException(nameof(propertyName), "The specified value must not be null.");
            }

            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Updates the preview.
        /// </summary>
        private void UpdatePreview()
        {
            this.PreviewColor = new SolidColorBrush(Color.FromRgb(this.R, this.G, this.B));
        }
    }
}
