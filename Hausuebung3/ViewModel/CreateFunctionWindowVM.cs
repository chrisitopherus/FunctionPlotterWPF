//-----------------------------------------------------------------------
// <copyright file="CreateFunctionWindowVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CreateFunctionWindowVM class which represents view model of the main window.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel
{
    using System;
    using System.Collections.ObjectModel;
    using System.Text;
    using Hausuebung3.Helper;
    using Hausuebung3.Helper.Function;
    using Hausuebung3.Model.Creation;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Functions.Polynomial;
    using Hausuebung3.ViewModel.Command;

    /// <summary>
    /// Defines the <see cref="CreateFunctionWindowVM" /> which represents view model of the main window.
    /// </summary>
    public class CreateFunctionWindowVM : ViewModelBase
    {
        /// <summary>
        /// Defines the plot function factory.
        /// </summary>
        private readonly FunctionFactory functionFactory = FunctionFactory.InitializeForPlot();

        /// <summary>
        /// Defines the selected function type.
        /// </summary>
        private FunctionTypeItem selectedType;

        /// <summary>
        /// Defines the selected polynomial degree.
        /// </summary>
        private byte selectedDegree;

        /// <summary>
        /// Defines the function that is being created.
        /// </summary>
        private PlotFunction currentFunction;

        /// <summary>
        /// Defines the function name.
        /// </summary>
        private string functionName = "a";

        /// <summary>
        /// Defines the amount of creations.
        /// </summary>
        private int amountOfCreations = 1;

        /// <summary>
        /// Defines the available polynomial degrees.
        /// </summary>
        private byte[] availableDegrees;

        /// <summary>
        /// Defines the available function type items.
        /// </summary>
        private ObservableCollection<FunctionTypeItem> functionTypeItems;

        /// <summary>
        /// Defines the command for creating a function.
        /// </summary>
        private ActionCommand createFunctionCommand;

        /// <summary>
        /// Defines the command for closing.
        /// </summary>
        private ActionCommand closeCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateFunctionWindowVM"/> class.
        /// </summary>
        public CreateFunctionWindowVM()
        {
            this.AvailableDegrees = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            this.Types = new ObservableCollection<FunctionTypeItem>(
                new FunctionTypeItem[]
                {
                    new FunctionTypeItem("Polynomial", FunctionType.Polynomial) { NeedSpecification = true },
                    new FunctionTypeItem("Cosinus", FunctionType.Cos),
                    new FunctionTypeItem("Sinus", FunctionType.Sin),
                    new FunctionTypeItem("Tangens", FunctionType.Tan),
                });
            this.InitializeCommands();
            this.FireOnRequestClose(EventArgs.Empty);
        }

        /// <summary>
        /// Defines the OnRequestClose.
        /// </summary>
        public event EventHandler OnRequestClose;

        /// <summary>
        /// Defines the OnNewFunction.
        /// </summary>
        public event EventHandler<NewFunctionEventArgs> OnNewFunction;

        /// <summary>
        /// Gets or sets the selected function type item.
        /// </summary>
        /// <value>The selected function type item.</value>
        public FunctionTypeItem SelectedType
        {
            get
            {
                return this.selectedType;
            }

            set
            {
                this.selectedType = value;
                this.UpdateCurrentFunction(value);
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the selected polynomial degree.
        /// </summary>
        /// <value>The selected polynomial degree.</value>
        public byte SelectedPolynomialDegree
        {
            get
            {
                return this.selectedDegree;
            }

            set
            {
                this.selectedDegree = value;
                this.FireOnPropertyChanged();
                this.CurrentFunction = new PolynomialFunction("New Function", value);
            }
        }

        /// <summary>
        /// Gets the available polynomial degrees.
        /// </summary>
        /// <value>The available polynomial degrees.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the degrees are null.
        /// </exception>
        public byte[] AvailableDegrees
        {
            get
            {
                return this.availableDegrees;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.AvailableDegrees));
                this.availableDegrees = value;
            }
        }

        /// <summary>
        /// Gets the available function types.
        /// </summary>
        /// <value>The available function types.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the types are null.
        /// </exception>
        public ObservableCollection<FunctionTypeItem> Types
        {
            get
            {
                return this.functionTypeItems;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Types));
                this.functionTypeItems = value;
            }
        }

        /// <summary>
        /// Gets or sets the current function.
        /// </summary>
        /// <value>The current function.</value>
        public PlotFunction CurrentFunction
        {
            get
            {
                return this.currentFunction;
            }

            set
            {
                this.currentFunction = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the function name.
        /// </summary>
        /// <value>The function name.</value>
        public string FunctionName
        {
            get
            {
                return this.functionName;
            }

            set
            {
                this.functionName = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets the command for creating a function.
        /// </summary>
        /// <value>The command for creating a function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand CreateFunctionCommand
        {
            get
            {
                return this.createFunctionCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.CreateFunctionCommand));
                this.createFunctionCommand = value;
            }
        }

        /// <summary>
        /// Gets the command for closing.
        /// </summary>
        /// <value>The command for closing.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand CloseCommand
        {
            get
            {
                return this.closeCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.CloseCommand));
                this.closeCommand = value;
            }
        }

        /// <summary>
        /// Fires the <see cref="OnRequestClose"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnRequestClose(EventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnRequestClose?.Invoke(this, e);
        }

        /// <summary>
        /// Fires the <see cref="OnNewFunction"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnNewFunction(NewFunctionEventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnNewFunction?.Invoke(this, e);
        }

        /// <summary>
        /// Initializes the commands.
        /// </summary>
        private void InitializeCommands()
        {
            this.CloseCommand = new ActionCommand(
                this.CloseCreation,
                () => true);
            this.CreateFunctionCommand = new ActionCommand(
                this.CreateFunction,
                () => this.CurrentFunction != null && this.FunctionName.Length != 0);
        }

        /// <summary>
        /// Updates the current function.
        /// </summary>
        /// <param name="item">The selected function type item.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the item is null.
        /// </exception>
        private void UpdateCurrentFunction(FunctionTypeItem item)
        {
            Validator.NotNull(item, nameof(item));
            this.CurrentFunction = this.functionFactory.Create(item.Type, this.FunctionName);
        }

        /// <summary>
        /// Creates a new function.
        /// </summary>
        private void CreateFunction()
        {
            this.CurrentFunction.Name = this.FunctionName;
            this.FireOnNewFunction(new NewFunctionEventArgs(this.CurrentFunction));
            this.amountOfCreations++;
            this.ResetState();
        }

        /// <summary>
        /// Closes the function creation.
        /// </summary>
        private void CloseCreation()
        {
            this.FireOnRequestClose(EventArgs.Empty);
        }

        /// <summary>
        /// Resets the input field state.
        /// </summary>
        private void ResetState()
        {
            this.UpdateCurrentFunction(this.SelectedType);
            this.FunctionName = this.NumberToLetters(this.amountOfCreations);
        }

        /// <summary>
        /// Converts a number to letters.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <returns>The converted <see cref="string"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the number is less than 1.
        /// </exception>
        private string NumberToLetters(int number)
        {
            Validator.NotLower(number, 1, nameof(number));
            StringBuilder result = new StringBuilder();
            while (number > 0)
            {
                number--;
                char letter = Convert.ToChar((number % 26) + 'a');
                result.Insert(0, letter);
                number /= 26;
            }

            return result.ToString();
        }
    }
}
