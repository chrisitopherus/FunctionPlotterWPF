//-----------------------------------------------------------------------
// <copyright file="MainWindowVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the MainWindowVM class which represents view model of the main window.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel
{
    using System;
    using System.IO;
    using System.Windows;
    using Hausuebung3.Helper;
    using Hausuebung3.Helper.File.FPLOT;
    using Hausuebung3.Helper.File.FPLOTSTATE;
    using Hausuebung3.Model.Creation;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Service;
    using Hausuebung3.View.Windows;
    using Hausuebung3.ViewModel.Command;
    using Hausuebung3.ViewModel.Menu;
    using Hausuebung3.ViewModel.Plot;

    /// <summary>
    /// Defines the <see cref="MainWindowVM" /> which represents view model of the main window.
    /// </summary>
    public class MainWindowVM : ViewModelBase
    {
        /// <summary>
        /// Defines the menu view model.
        /// </summary>
        private MenuVM menuVM;

        /// <summary>
        /// Defines the plot view model.
        /// </summary>
        private PlotVM plotVM;

        /// <summary>
        /// Defines the settings view model.
        /// </summary>
        private SettingsVM settingsVM;

        /// <summary>
        /// Defines the selected function config.
        /// </summary>
        private FunctionConfiguration selectedFunctionConfig;

        /// <summary>
        /// Defines the function serializer.
        /// </summary>
        private FunctionConfigurationSerializer functionSerializer = new FunctionConfigurationSerializer();

        /// <summary>
        /// Defines the utility to deserialize functions.
        /// </summary>
        private FunctionConfigurationDeserializer functionDeserializer = new FunctionConfigurationDeserializer();

        /// <summary>
        /// Defines the file service.
        /// </summary>
        private IFileService fileService = new FileService();

        /// <summary>
        /// Defines the settings serializer.
        /// </summary>
        private PlotSettingsSerializer settingsSerializer = new PlotSettingsSerializer();

        /// <summary>
        /// Defines the an utility to deserialize the settings.
        /// </summary>
        private PlotSettingsDeserializer settingsDeserializer = new PlotSettingsDeserializer();

        /// <summary>
        /// Defines the window service.
        /// </summary>
        private IOpenWindowService windowService = new OpenWindowService();

        /// <summary>
        /// Defines the command for opening the function creating.
        /// </summary>
        private ActionParameterCommand<Window> openFunctionCreationCommand;

        /// <summary>
        /// Defines the command for deleting a function.
        /// </summary>
        private ActionParameterCommand<FunctionConfiguration> deleteFunctionCommand;

        /// <summary>
        /// Defines the command for showing the settings.
        /// </summary>
        private ActionCommand showSettingsCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowVM"/> class.
        /// </summary>
        public MainWindowVM()
        {
            this.MenuVM = new MenuVM(new FileDialogService());
            this.PlotVM = new PlotVM();
            this.SettingsVM = new SettingsVM(this.PlotVM);
            this.MenuVM.OnImportRequest += this.MenuVMOnImportRequestHandler;
            this.MenuVM.OnExportRequest += this.MenuVMOnExportRequestHandler;
            this.InitializeCommands();
        }

        /// <summary>
        /// Gets the command for opening the function creation.
        /// </summary>
        /// <value>The command for opening the function creation.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionParameterCommand<Window> OpenFunctionCreationCommand
        {
            get
            {
                return this.openFunctionCreationCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.OpenFunctionCreationCommand));
                this.openFunctionCreationCommand = value;
            }
        }

        /// <summary>
        /// Gets the command for opening the function creation.
        /// </summary>
        /// <value>The command for opening the function creation.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand ShowSettingsCommand
        {
            get
            {
                return this.showSettingsCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.ShowSettingsCommand));
                this.showSettingsCommand = value;
            }
        }

        /// <summary>
        /// Gets the command for deleting the a function.
        /// </summary>
        /// <value>The command for deleting the a function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionParameterCommand<FunctionConfiguration> DeleteFunctionCommand
        {
            get
            {
                return this.deleteFunctionCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.DeleteFunctionCommand));
                this.deleteFunctionCommand = value;
            }
        }

        /// <summary>
        /// Gets the menu view model.
        /// </summary>
        /// <value>The menu view model.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the menu view model is null.
        /// </exception>
        public MenuVM MenuVM
        {
            get
            {
                return this.menuVM;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.MenuVM));
                this.menuVM = value;
            }
        }

        /// <summary>
        /// Gets the plot view model.
        /// </summary>
        /// <value>The plot view model.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the plot view model is null.
        /// </exception>
        public PlotVM PlotVM
        {
            get
            {
                return this.plotVM;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.PlotVM));
                this.plotVM = value;
            }
        }

        /// <summary>
        /// Gets the settings view model.
        /// </summary>
        /// <value>The settings view model.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings view model is null.
        /// </exception>
        public SettingsVM SettingsVM
        {
            get
            {
                return this.settingsVM;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.SettingsVM));
                this.settingsVM = value;
            }
        }

        /// <summary>
        /// Gets or sets the selected function configuration.
        /// </summary>
        /// <value>The selected function configuration.</value>
        public FunctionConfiguration SelectedFunctionConfig
        {
            get
            {
                return this.selectedFunctionConfig;
            }

            set
            {
                this.selectedFunctionConfig = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Saves the current application state.
        /// </summary>
        public void SaveState()
        {
            try
            {
                byte[] buffer = this.settingsSerializer.Serialize(this.PlotVM.Settings);
                this.fileService.Write("application.fplotstate", buffer);
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// Loads the saved application state.
        /// </summary>
        public void LoadState()
        {
            try
            {
                var settings = this.settingsDeserializer.DeserializeFromFile("application.fplotstate");
                this.PlotVM.ImportState(settings);
            }
            catch
            {
                // start with default state.
            }
        }

        /// <summary>
        /// Handles an import request.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        public void MenuVMOnImportRequestHandler(object sender, MenuVMPathEventArgs e)
        {
            try
            {
                var functions = this.functionDeserializer.DeserializeFromFile(e.Path);
                this.PlotVM.ReplaceFunctions(functions);
                MessageBox.Show("Imported");
            }
            catch
            {
                MessageBox.Show("Failed to import!");
            }
        }

        /// <summary>
        /// Handles an export request.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        public void MenuVMOnExportRequestHandler(object sender, MenuVMPathEventArgs e)
        {
            try
            {
                using (var fs = new FileStream(e.Path, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var buffer = this.functionSerializer.Serialize(this.PlotVM.Settings.FunctionConfigs);
                    fs.Write(buffer, 0, buffer.Length);
                }

                MessageBox.Show("Exported");
            }
            catch
            {
                MessageBox.Show("Failed to export.");
            }
        }

        /// <summary>
        /// Initializes the commands.
        /// </summary>
        private void InitializeCommands()
        {
            this.OpenFunctionCreationCommand = new ActionParameterCommand<Window>(
                this.OpenFunctionCreation,
                () => true);

            this.ShowSettingsCommand = new ActionCommand(
                () => this.SettingsVM.Visibility = Visibility.Visible,
                () => true);

            this.DeleteFunctionCommand = new ActionParameterCommand<FunctionConfiguration>(
                config => this.PlotVM.Settings.FunctionConfigs.Remove(config),
                () => true);
        }

        /// <summary>
        /// Opens the function creation.
        /// </summary>
        /// <param name="window">The window.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the window is null.
        /// </exception>
        private void OpenFunctionCreation(Window window)
        {
            Validator.NotNull(window, nameof(window));
            var vm = new CreateFunctionWindowVM();
            var creationWindow = new CreateFunctionWindow(vm) { Owner = window };
            this.windowService.OpenFunctionCreationWindow(creationWindow);
            vm.OnNewFunction += this.OnNewFunctionHandler;
        }

        /// <summary>
        /// Creates a new function.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnNewFunctionHandler(object sender, NewFunctionEventArgs e)
        {
            this.PlotVM.Settings.FunctionConfigs.Add(new FunctionConfiguration(e.Function) { Color = ColorHelper.GenerateRandomBrush() });
        }
    }
}
