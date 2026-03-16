angular.module('AndrewEhloOrg.TestR')
    .factory('AndrewEhloOrg.TestR.webApi', ['$resource', function ($resource) {
        return $resource('api/test-r');
    }]);
