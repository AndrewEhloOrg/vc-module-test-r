// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestR';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestRState', {
                    url: '/test-r',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestR.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestR)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-r',
                icon: 'fa fa-cube',
                title: 'TestR',
                priority: 100,
                action: function () { $state.go('workspace.TestRState'); },
                permission: 'test-r:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
