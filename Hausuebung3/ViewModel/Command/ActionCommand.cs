//-----------------------------------------------------------------------
// <copyright file="ActionCommand.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ActionCommand class which represents a command with an specified action.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Command
{
    using System;
    using System.Windows.Input;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="ActionCommand"/> which represents a command with an specified action.
    /// </summary>
    public class ActionCommand : ICommand
    {
        /// <summary>
        /// Defines the action to be executed.
        /// </summary>
        private readonly Action execute;

        /// <summary>
        /// Defines the predicate whether the command can execute.
        /// </summary>
        private readonly Func<bool> canExecute;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionCommand"/> class.
        /// </summary>
        /// <param name="execute">The action to execute when the command is invoked.</param>
        /// <param name="canExecute">The function to determine if the command can be executed.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the action is null or
        /// ...the function is null.
        /// </exception>
        public ActionCommand(Action execute, Func<bool> canExecute)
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
        /// <param name="_">This parameter is not used.</param>
        public void Execute(object _)
        {
            this.execute();
        }
    }
}
