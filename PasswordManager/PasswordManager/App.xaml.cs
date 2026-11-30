using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PasswordManager.Data.Commands.AddCommands;
using PasswordManager.Data.Commands.DeleteCommands;
using PasswordManager.Data.Commands.GetAllCommands;
using PasswordManager.Data.Commands.OtherCommands;
using PasswordManager.Data.Commands.UpdateCommands;
using PasswordManager.Data.Services;
using PasswordManager.Data.Services.Encryption;
using PasswordManager.Data.Services.IServices;
using PasswordManager.Data.Utilities;
using PasswordManager.Domain.Commands;
using PasswordManager.Domain.DataAccess.Password;
using PasswordManager.Domain.DataAccess.Setting;
using PasswordManager.Domain.Models;
using PasswordManager.Domain.Models.Config;
using PasswordManager.Localization;
using PasswordManager.Services;
using PasswordManager.Services.Encryption;
using PasswordManager.Services.Encryption.PasswordManager.Services.Encryption;
using PasswordManager.Stores;
using PasswordManager.ViewModels;
using PasswordManager.ViewModels.PasswordViewModels;
using PasswordManager.ViewModels.PasswordViewModels.Components;
using PasswordManager.ViewModels.PopUpViewModels;
using PasswordManager.Views;
using System.Collections.ObjectModel;
using System.Windows;
using System.IO;

namespace PasswordManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //.net genereic host is doing more than dependency injection
        //It also handles app configuration with app settings like Json and other infrastructures like login, But This program is Handle own setting parts
        private readonly IHost host;
        private FileStream? _sessionLock;

        public App()
        {
            //The followings are registers as a singeltone since they store our application state.
            //Register our services
            host = Host.CreateDefaultBuilder().ConfigureServices((context, service) =>
            {
                //The followings are registers as a singeltone since they store our application state.
                //Register our services

                service.AddSingleton<FileTypeList>();
                service.AddSingleton<EncryptionTypeList>();
                service.AddSingleton<ThemeList>();
                service.AddSingleton<Language>();
                service.AddSingleton<VaultSettings>();
                service.AddSingleton<VaultMigration>();
                service.AddSingleton<SettingDao>(CreateSettingDao);

                service.AddSingleton<NavigationStore>();
                service.AddSingleton<ModalNavigationStore>();
                service.AddSingleton<SettingModel>();
                service.AddSingleton<SettingDataStore>(x => new SettingDataStore(x.GetRequiredService<EncryptionTypeList>(), x.GetRequiredService<FileTypeList>(), x.GetRequiredService<ThemeList>(), x.GetRequiredService<SettingModel>(), x.GetRequiredService<SettingDao>(), x.GetRequiredService<VaultMigration>()));
                service.AddSingleton<PasswordDao>((x) => CreatePasswordDao(x));
                service.AddSingleton<PasswordListStore>((x) => new PasswordListStore( x.GetRequiredService<PasswordDao>(), x.GetRequiredService<SettingDataStore>(), x.GetRequiredService<IRandomGenerator>()));

                service.AddSingleton<IGetAllItemWithSettingCommand<PasswordModel>, GetAllPasswordItemCommand>();
                service.AddSingleton<IDeleteItemWithSettingCommand<PasswordModel>, DeletePasswordItemCommand>();
                service.AddSingleton<IUpdateItemWithSettingCommand<PasswordModel>, UpdatePasswordItemCommand>();
                service.AddSingleton<IAddItemWithSettingCommand<PasswordModel>, AddPasswordItemCommand>();
                service.AddSingleton<IUpdateItemsWithSettingCommand<PasswordModel>, UpdatePasswordItemsCommand>();
                service.AddSingleton<IExportDataCommand, ExportDataCommand>();
                service.AddSingleton<IImportDataCommand, ImportDataCommand>();

                service.AddSingleton<IGetItemWithSettingCommand<SettingModel>, GetSettingItemCommand >();
                service.AddSingleton<IAddItemReturnWithItCommand<SettingModel>, AddSettingItemCommand>();

                service.AddSingleton<IDeleteFileCommand, DeleteFileCommand>();

                service.AddSingleton<IReversePasswordCommand, ReversePasswordCommand>();
                service.AddSingleton<IFileJSONService<PasswordModel>, FileJSONService<PasswordModel>>();
                service.AddSingleton<IFileTXTService, FileTXTService>();
                service.AddSingleton<IUpdateItemReturnWithItCommand<SettingModel>, UpdateSettingItemCommand>();
                service.AddSingleton<IDeleteItemWithSettingCommand<PasswordModel>, DeletePasswordItemCommand>();
                service.AddSingleton<IAddItemReturnWithItCommand<SettingModel>, AddSettingItemCommand>();
                service.AddSingleton<IFileJSONService<SettingModel>, FileJSONService<SettingModel>>();
                service.AddSingleton<IGetAllItemWithSettingCommand<PasswordModel>, GetAllPasswordItemCommand>();
                service.AddSingleton<IGetItemWithSettingCommand<SettingModel>, GetSettingItemCommand>();
                service.AddSingleton<IUpdateItemsWithSettingCommand<PasswordModel>, UpdatePasswordItemsCommand>();

                service.AddSingleton<IUpdateItemWithSettingCommand<PasswordModel>, UpdatePasswordItemCommand>();
                service.AddSingleton<IReversePasswordCommand, ReversePasswordCommand>();

                service.AddSingleton<IRandomGenerator, RandomGenerator>();
                service.AddSingleton<IZIPService, ZIPService>();
                service.AddSingleton<IExportDataCommand, ExportDataCommand>();
                service.AddSingleton<IImportDataCommand, ImportDataCommand>();

                service.AddSingleton<VaultSession>();
                service.AddSingleton<PasswordStorage>();
                service.AddSingleton<IAesEncryptionService, AesEncryptionService>();
                service.AddSingleton<IRijndaelEncryptionService, RijndaelEncryptionService>();

                service.AddTransient<SettingViewModel>(x => CreateSettingViewModel(x));
               
                //Not need a factory function because all the dependencies for the service are already registered in dependency injection
                service.AddSingleton<CloseModalNavigationService>();

                //Navigation pages are initial register here and using the defined page
                service.AddSingleton<INavigationService>(x => CreateWelcomeNavigationService(x));

                service.AddSingleton<WelcomeViewModel>(x => CreateWelcomeViewModel(x));

                //Register ViewModel as Trnsient in Dependency Injection 
                //Using Transient because the ViewModels are disposed
                //Case of disposing ViewModels, then they will not be resuable again what results a new istance of them.
                //generate the same instance everytime even it was disposed of thats instance

                service.AddTransient<PasswordViewModel>(x => CreatePasswordViewModel(x));

                service.AddTransient<DashBoardViewModel>(x => new DashBoardViewModel(CreateNavigationSideModel(x)));
                service.AddTransient<PasswordListViewModel>(x => CreatePasswordListViewModelLoad(x));
                service.AddTransient<AddPasswordViewModel>(x => new AddPasswordViewModel(CreateAddPasswordDetailFormViewModel(x), x.GetRequiredService<PasswordListStore>(), x.GetRequiredService<CloseModalNavigationService>(), CreatePasswordGeneratorNavigationService(x)));
                service.AddTransient<EditPasswordViewModel>(x => new EditPasswordViewModel(x.GetRequiredService<PasswordListStore>(), x.GetRequiredService<PasswordModel>(), x.GetRequiredService<CloseModalNavigationService>(), CreatePasswordGeneratorNavigationService(x)));

                service.AddSingleton<AboutViewModel>(x => new AboutViewModel());
                service.AddTransient<ConformationViewModel>(x => new ConformationViewModel("Header", "Descrioption"));
                service.AddTransient<SearchPasswordViewModel>(x => new SearchPasswordViewModel());
                service.AddTransient<NavigationSideViewModel>(CreateNavigationSideModel);

                //Register MainViewModel since only one of it is used in the whole application
                //The MainViewModel depends on the NavigationStore and  the ModalNavigationStore what are already registered in the services earlier
                service.AddSingleton<MainWindowViewModel>();

                //Register MainWindow as the following since only one of it used.
                //Using a factory function since the DateContext should be set here
                service.AddSingleton<MainWindow>(x => new MainWindow()
                {
                    DataContext = x.GetRequiredService<MainWindowViewModel>()
                });
            }).Build();
        }

        protected void ApplicationStart(object sender, StartupEventArgs e)
        {
            try
            {
                Directory.CreateDirectory("Setting");
                _sessionLock = new FileStream(Path.Combine("Setting", ".session.lock"),
                    FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(UiLanguage.Text("ProfileUnavailable"));
                Shutdown();

                return;
            }

            host.Start();
            //One Solution --> register all navigation service into the provider to one by one
            //make sence to register multiple INavigationServices
            INavigationService navigationSerice = host.Services.GetRequiredService<INavigationService>();
            navigationSerice.Navigate();

            var MainWindow = host.Services.GetRequiredService<MainWindow>();
            MainWindow.Show();
        }

        private PasswordDao CreatePasswordDao(IServiceProvider serviceProvider) =>new PasswordDao(
                                    serviceProvider.GetRequiredService<IGetAllItemWithSettingCommand<PasswordModel>>(),
                                    serviceProvider.GetRequiredService<IAddItemWithSettingCommand<PasswordModel>>(),
                                    serviceProvider.GetRequiredService<IUpdateItemsWithSettingCommand<PasswordModel>>(),
                                    serviceProvider.GetRequiredService<IDeleteItemWithSettingCommand<PasswordModel>>(),
                                    serviceProvider.GetRequiredService<IUpdateItemWithSettingCommand<PasswordModel>>(),
                                    serviceProvider.GetRequiredService<IDeleteFileCommand>(),
                                    serviceProvider.GetRequiredService<IReversePasswordCommand>());


        private SettingDao CreateSettingDao(IServiceProvider serviceProvider) => new SettingDao(
                                serviceProvider.GetRequiredService<IGetItemWithSettingCommand<SettingModel>>(),
                                serviceProvider.GetRequiredService<IAddItemReturnWithItCommand<SettingModel>>(),
                                serviceProvider.GetRequiredService<IUpdateItemReturnWithItCommand<SettingModel>>(),
                                serviceProvider.GetRequiredService<IExportDataCommand>(),
                                serviceProvider.GetRequiredService<IImportDataCommand>());

        private SettingViewModel CreateSettingViewModel(IServiceProvider serviceProvider) =>
            new SettingViewModel(serviceProvider.GetRequiredService<SettingDataStore>(),
                serviceProvider.GetRequiredService<CloseModalNavigationService>(),
                serviceProvider.GetRequiredService<ModalNavigationStore>(), serviceProvider.GetRequiredService<VaultSettings>(),
                serviceProvider.GetRequiredService<Language>());

        private PasswordListViewModel CreatePasswordListViewModelLoad(IServiceProvider serviceProvider) =>
            PasswordListViewModel.LoadPasswordListViewModel(serviceProvider.GetRequiredService<PasswordListStore>(),
                serviceProvider.GetRequiredService<ModalNavigationStore>(),
                serviceProvider.GetRequiredService<CloseModalNavigationService>());

        private WelcomeViewModel CreateWelcomeViewModel(IServiceProvider serviceProvider)
        {
            CompositeNavigationService navigationService =
                new CompositeNavigationService(serviceProvider.GetRequiredService<CloseModalNavigationService>(),
                CreateDashBoardNavigationService(serviceProvider));

            return new WelcomeViewModel(serviceProvider.GetRequiredService<SettingDataStore>(),
                serviceProvider.GetRequiredService<VaultSession>(), serviceProvider.GetRequiredService<PasswordStorage>(), navigationService, serviceProvider.GetRequiredService<Language>());
        }

        private PasswordDetailFormViewModel CreateAddPasswordDetailFormViewModel(IServiceProvider serviceProvider) =>
            new PasswordDetailFormViewModel("Add");

        private INavigationService CreateAddPasswordNavigationViewModel(IServiceProvider serviceProvider) =>
            new NavigationService<AddPasswordViewModel>(serviceProvider.GetRequiredService<ModalNavigationStore>(),
                () => serviceProvider.GetRequiredService<AddPasswordViewModel>());

        private INavigationService CreateWelcomeNavigationService(IServiceProvider serviceProvider) =>
            new NavigationService<WelcomeViewModel>(serviceProvider.GetRequiredService<NavigationStore>(), 
                () => serviceProvider.GetRequiredService<WelcomeViewModel>());
        private INavigationService CreateDashBoardNavigationService(IServiceProvider serviceProvider) =>
                new NavigationService<DashBoardViewModel>(serviceProvider.GetRequiredService<NavigationStore>(),
                () => serviceProvider.GetRequiredService<DashBoardViewModel>());

        private INavigationService CreateSettingdNavigationService(IServiceProvider serviceProvider) =>
                new NavigationLayoutService<SettingViewModel>(serviceProvider.GetRequiredService<NavigationStore>(),
                () => serviceProvider.GetRequiredService<SettingViewModel>(),
                () => serviceProvider.GetRequiredService<NavigationSideViewModel>(), "Captain - Content");

        private INavigationService CreateAboutNavigationService(IServiceProvider serviceProvider) =>
                new NavigationLayoutService<AboutViewModel>(serviceProvider.GetRequiredService<NavigationStore>(),
                () => serviceProvider.GetRequiredService<AboutViewModel>(),
                () => serviceProvider.GetRequiredService<NavigationSideViewModel>(), "Captain - Content");


        private INavigationService CreatePasswordNavigationService(IServiceProvider serviceProvider) =>
                new NavigationLayoutService<PasswordViewModel>(serviceProvider.GetRequiredService<NavigationStore>(),
                () => serviceProvider.GetRequiredService<PasswordViewModel>(),
                () => serviceProvider.GetRequiredService<NavigationSideViewModel>(), "Captain - Content");

        private NavigationSideViewModel CreateNavigationSideModel(IServiceProvider serviceProvider)
        => new NavigationSideViewModel(
            CreateSettingdNavigationService(serviceProvider),
            CreateDashBoardNavigationService(serviceProvider),
            CreateAboutNavigationService(serviceProvider),
            CreatePasswordNavigationService(serviceProvider),
            serviceProvider.GetRequiredService<NavigationStore>());

        private PasswordViewModel CreatePasswordViewModel(IServiceProvider serviceProvider)
            => new PasswordViewModel(serviceProvider.GetRequiredService<PasswordListStore>(),
                CreatePasswordListViewModelLoad(serviceProvider),
                CreateAddPasswordNavigationViewModel(serviceProvider),
                serviceProvider.GetRequiredService<ModalNavigationStore>(),
                serviceProvider.GetRequiredService<CloseModalNavigationService>());

        private INavigationService CreatePasswordGeneratorNavigationService(IServiceProvider x)
        {
            var modalStore = x.GetRequiredService<ModalNavigationStore>();

            return new NavigationModalService<PasswordGeneratorViewModel>(
                modalStore,
                () =>
                {
                    modalStore.PreviousChildView = modalStore.CurrentChildView;
                    return new PasswordGeneratorViewModel(modalStore);
                });
        }

        protected void Application_Exit(object sender, ExitEventArgs e)
        {
            host.StopAsync();
            host.Dispose();
            _sessionLock?.Dispose();
        }
    }
}
