# Changelog

## [0.1.0](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/compare/v0.1.0-alpha.1...v0.1.0) (2026-11-30)


### ⚠ BREAKING CHANGES

* rename the public API to match the package ([#10](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/10))
* make request and response records internal ([#8](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/8))
* remove email support ([#7](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/7))

### Features

* remove email support ([#7](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/7)) ([199bb03](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/199bb03c98f969e5040b44f1fd4931c759368de1))


### Bug Fixes

* always check for an enabled admin at startup ([#2](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/2)) ([621c4df](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/621c4df5d910d74efc82756422337a97988aafbf))
* reject a negative security stamp validation interval ([#5](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/5)) ([eccccd3](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/eccccd3d473e039dbbc7415ee2c6138ec055637f))
* return an error when a password reset cannot clear the lockout ([#3](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/3)) ([f7d5f12](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/f7d5f1280e9295643ccc73e914dcec3d6c926144))
* stop sign-in revealing whether a username exists ([#1](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/1)) ([8e16b4f](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/8e16b4f6eb8713a5dff2c825b826103d4a46df09))
* use JSON casing for required-field validation keys ([#4](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/4)) ([bd11dff](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/bd11dff1aaf3eb6a8e22152103b054b114d2177f))


### Performance Improvements

* read the user list without change tracking ([#9](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/9)) ([29d129f](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/29d129fb49320ff8c44284bae56ec0cf0abf179a))


### Code Refactoring

* make request and response records internal ([#8](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/8)) ([24c6a6f](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/24c6a6fbcfcc33803813bb0416a470de44c14daf))
* rename the public API to match the package ([#10](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/issues/10)) ([039be99](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/commit/039be997f4b7dc2da2a541cac77cdc16c65dad27))

## [0.1.0-alpha.1](https://github.com/dannygoodacre/DannyGoodacre.InviteOnly/releases/tag/v0.1.0-alpha.1) (2026-11-15)

Initial preview release: invite-code registration, account disabling, and admin management on ASP.NET Core Identity.
