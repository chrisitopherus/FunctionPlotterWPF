//-----------------------------------------------------------------------
// <copyright file="ActionParameterCommand.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ActionParameterCommand class which represents a command with an specified action.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Command
{
    using System;
    using System.Windows.Input;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="ActionParameterCommand{TParameter}"/> which represents a command with an specified action.
    /// </summary>
    /// <typeparam name="TParameter">The parameter of the command.</typeparam>
    public class ActionParameterCommand<TParameter> : ICommand
    {
        /// <summary>
        /// Defines action to be executed with a parameter.
        /// </summary>
        private readonly Action<TParameter> execute;

        /// <summary>
        /// Defines the predicate whether the command can execute.
        /// </summary>
        private readonly Func<bool> canExecute;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionParameterCommand{TParameter}"/> class.
        /// </summary>
        /// <param name="execute">The action to execute when the command is invoked.</param>
        /// <param name="canExecute">The function to determine if the command can be executed.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the action is null or
        /// ...the function is null.
        /// </exception>
        public ActionParameterCommand(Action<TParameter> execute, Func<bool> canExecute)
        {
            Validator.NotNull(execute, nameof(execute));
            Validator.NotNull(canExecute, nameof(canExecute));
            this.execute = execute;
            this.canExecute = canExecute;
        }

        /// <summary>
        /// Occurs when changes occur that affect whether the command should execute.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Determines whether the command can execute in its current state.
        /// </summary>
        /// <param name="_">This parameter is not used.</param>
        /// <returns>Whether the command can execute.</returns>
        public bool CanExecute(object _)
        {
            return this.canExecute();
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="parameter">The parameter of the command.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the provided parameter is not of type <see cref="TParameter"/>.
        /// </exception>
        public void Execute(object parameter)
        {
            try
            {
                this.execute((TParameter)parameter);
            }
            catch
            {
                throw new ArgumentOutOfRangeException(nameof(parameter), $"The provided parameters must be of type {nameof(TParameter)}");
            }
        }
    }
}
