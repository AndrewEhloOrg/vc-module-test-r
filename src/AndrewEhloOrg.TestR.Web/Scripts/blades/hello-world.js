angular.module('AndrewEhloOrg.TestR')
    .controller('AndrewEhloOrg.TestR.helloWorldController', ['$scope', 'AndrewEhloOrg.TestR.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestR';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestR.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
