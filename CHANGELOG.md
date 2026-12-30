# Changelog

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v2.0.1...v2.0.2) (2026-12-30)


### Bug Fixes

* ignore stale timer callbacks, re-arm timed states once, pin exact gates ([#260](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/260)) ([a28b29d](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a28b29d2899b455e291121f11dc25f733d0829f5))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v2.0.0...v2.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#243](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/243)) ([18e7b43](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/18e7b43fa35a2c27cd6296198c641d1f2cb1f91f))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.8.1...v2.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* net8.0 and net9.0 assets are no longer shipped; ZSM0023, a state machine nested in a containing type that is not partial, is now an error; ZSM0022, When = true on a concurrent machine or a group part, is now an error. See the Behaviour change section of the pull request for migration steps.

### Features

* target net10.0 and net11.0, drop net8.0 and net9.0 ([4cec4a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/4cec4a310ced0844474fddbb312788849b15480d))


### Bug Fixes

* report ZSM0022 as an error when When = true is ignored on a concurrent machine or a group part ([4cec4a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/4cec4a310ced0844474fddbb312788849b15480d))
* report ZSM0023 as an error instead of skipping generation for a nested machine silently ([4cec4a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/4cec4a310ced0844474fddbb312788849b15480d))

## [1.8.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.8.0...v1.8.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#232](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/232)) ([166abcb](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/166abcbc50d01229d54123c13b556b2898e85842))

## [1.8.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.7.0...v1.8.0) (2026-11-11)


### Features

* add net11.0 target ([#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/219)) ([a37d4c1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a37d4c1fbf4737fee654d0c6bb7bcc02bb362c09))


### Documentation

* add context7.json to claim the library on Context7 ([#216](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/216)) ([be72ae9](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/be72ae9ca50c80e640b82908c5aba783b8945224))

## [1.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.6...v1.7.0) (2026-10-28)


### Features

* generate a public static Restore to rebuild a persisted state ([#202](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/202)) ([31a8565](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/31a8565d52f01013d0cb1ae69e6f03a5f654d3ae)), closes [#201](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/201)
* generate GroupState, CurrentState and Restore for state machine groups ([#207](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/207)) ([984016b](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/984016b3850d3df4eb9850c11f7cd4e874d28480)), closes [#205](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/205)


### Bug Fixes

* never arm the initial state timer while restoring a persisted state ([#206](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/206)) ([99e835b](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/99e835b4a8f6f0ead5ff38ae7bc0c3d84a4b7336))

## [1.6.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.5...v1.6.6) (2026-10-21)


### Documentation

* re-run the benchmarks pinned, with three launches ([#194](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/194)) ([617fe9e](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/617fe9eb6b5765faccf77e83ac8b6987fdf69039))

## [1.6.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.4...v1.6.5) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#181](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/181)) ([7505455](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/75054553fd8346a476b960a723de386c1563cde6))

## [1.6.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.3...v1.6.4) (2026-10-15)


### Documentation

* document every shipped feature and fix README samples ([#177](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/177)) ([12bab64](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/12bab64d8e2636c2426eab0975af6244b89b254a))

## [1.6.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.2...v1.6.3) (2026-10-11)


### Tests

* reset benchmark machines in place so TryFire rows show 0 B ([#171](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/171)) ([fa9a694](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/fa9a69480a0a574d32bc2146e34522a3020ac067))

## [1.6.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.1...v1.6.2) (2026-09-30)


### Bug Fixes

* **generator:** accept records and record structs as state machine hosts ([#163](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/163)) ([b3c0122](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/b3c012262a282e8ec26a04bea3875949f3273d95)), closes [#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/161)
* **generator:** generate nested, generic and keyword-named machines into the host ([daf5d8c](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/daf5d8c7a73579a657486681305e3b09e8d665bf))
* **generator:** report machines whose names differ only in case instead of failing all of them ([daf5d8c](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/daf5d8c7a73579a657486681305e3b09e8d665bf))
* **generator:** warn that copies of a timed record machine share its timers ([#165](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/165)) ([33dc666](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/33dc666e3ff36fc229328790a5dddfe10da081c6)), closes [#162](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/162)
* name generated files after the host's namespace and containing types ([#158](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/158)) ([9dcae66](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/9dcae669b2646f80fc7c7422b21e5841f066273c)), closes [#156](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/156)

## [1.6.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.6.0...v1.6.1) (2026-09-28)


### Bug Fixes

* mark released analyzer rules and public api as shipped and automate the move ([#153](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/153)) ([ce7892b](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/ce7892b0befd043dd1d165046269d225c0c34c0b))
* report ZSM diagnostics at the attribute, argument or member they are about ([#155](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/155)) ([2d9fe80](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/2d9fe80e529aa8efe76658d06ecca6297e846d13))

## [1.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.5.4...v1.6.0) (2026-09-27)


### Features

* warn with ZSM0022 when When = true is ignored on a concurrent machine ([#148](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/148)) ([671843d](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/671843d6023bc228101cbcc4003d3b6a94902616))


### Bug Fixes

* drop the [guard] label from concurrent edges in the Mermaid diagram ([#150](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/150)) ([a2ea903](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a2ea9031e3fe286ea2a4facd1b4d52009d8e5283)), closes [#149](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/149)
* flag a single-use trigger as ZSM0003 only when its name is close to a reused trigger ([#147](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/147)) ([7896c58](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/7896c58638474fb212f6ad0078238be717ed9e4e))
* keep the state change of a struct sub-machine in a composite state ([62943ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/62943ee428b7290bd6865a46c0c9e9dd54c27933))
* struct state machines without a user constructor now compile ([62943ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/62943ee428b7290bd6865a46c0c9e9dd54c27933))


### Performance

* mark Current readonly on generated struct state machines ([62943ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/62943ee428b7290bd6865a46c0c9e9dd54c27933))

## [1.5.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.5.3...v1.5.4) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#120](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/120)) ([29d5e17](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/29d5e17d1c74ca7b8577bc5a05150da4d8772098))

## [1.5.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.5.2...v1.5.3) (2026-09-19)


### Bug Fixes

* **ci:** stamp the assembly version when publishing from a manifest ([#115](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/115)) ([e4788b7](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/e4788b7f2eaece6d5cbab8574fe1b6467bb7a857))

## [1.5.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.5.1...v1.5.2) (2026-08-07)


### Bug Fixes

* **generator:** suppress EPS06 for Roslyn 4.14's larger pipeline struct ([#48](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/48)) ([7c3bdfa](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/7c3bdfa35111a14cb42757629824509f55c7c033))

## [1.5.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.5.0...v1.5.1) (2026-05-24)


### Documentation

* **backlog:** mark B1-B5 shipped with PR references ([#31](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/31)) ([a5c3b05](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a5c3b052c54f231ca652c27934be764bccff53c3))

## [1.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.4.0...v1.5.0) (2026-05-23)


### Features

* Mermaid diagram export (B4) + initial-state arm fix ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/29)) ([ca73708](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/ca737085b0bb42e0d58354164294e3d86f8dbb68))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.3.0...v1.4.0) (2026-05-23)


### Features

* timeout transitions + concurrent state parts (B3+B5) ([#27](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/27)) ([c41b019](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/c41b019da2b1be91e9d7e8adb13cafbf6ba8ea22))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.2.0...v1.3.0) (2026-05-22)


### Features

* composite states + shallow history (backlog B1+B2) ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/25)) ([d0374b5](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/d0374b59f3cc6b029721b8e32d48600da7b99ef9))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.1.2...v1.2.0) (2026-05-13)


### Features

* **benchmarks:** add Stateless as competitor ([#22](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/22)) ([596141f](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/596141fd7c6bc878b2480a19f8d098de91392d2e))


### Documentation

* **performance:** clarify that Fire-valid row includes Stateless config rebuild ([#24](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/24)) ([5efce95](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/5efce95bf46b7bc220734da08c31980c20e1f411))

## [1.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.1.1...v1.1.2) (2026-05-12)


### Bug Fixes

* **readme:** absolute GitHub URLs so nuget.org links resolve ([#20](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/20)) ([d70724c](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/d70724c9274767952666a95f941a254962662e94))

## [1.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.1.0...v1.1.1) (2026-05-03)


### Bug Fixes

* **release-please:** drop pre-major flags (package is post-1.0) ([#15](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/15)) ([0c0ecbc](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/0c0ecbc4b969fde013c6399b93c5260c88cf1a5b))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.0.4...v1.1.0) (2026-05-01)


### Features

* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#13](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/issues/13)) ([7512258](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/7512258b9aae0a1d1e6982e1dda83ccc79ed5455))

## [1.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.0.3...v1.0.4) (2026-04-30)


### Bug Fixes

* stop publishing broken stand-alone generator nupkg ([a9bfcf1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a9bfcf1cf6392498f93d778a620eb07623dba78a))
* stop publishing broken stand-alone generator nupkg ([6f29289](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/6f29289e2a31a6d34fcf8682c5ee6d5169445dd1))

## [1.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.0.2...v1.0.3) (2026-04-29)


### Documentation

* **readme:** standardize 5-badge set ([bc7a8d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/bc7a8d5252fe78c2d26a0ef6b9f5101103db6d4c))
* **readme:** standardize 5-badge set (NuGet/Build/License/AOT/Sponsors) ([c9ca4d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/c9ca4d59ef51901ab0034e06cf103a1c2154a1c4))

## [1.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.0.1...v1.0.2) (2026-04-28)


### Documentation

* add GitHub Sponsors badge to README ([93ba23d](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/93ba23d736f027f76aa0965f235182612200777b))
* add GitHub Sponsors badge to README ([324f0c1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/324f0c1535b2ac32ffb989a2f776da90b454f8b4))

## [1.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/compare/v1.0.0...v1.0.1) (2026-04-19)


### Documentation

* fill in all stub documentation pages ([5132349](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/5132349e2ce1af21a59a201cb321813eb309fd3d))

## 1.0.0 (2026-04-18)


### Features

* add BenchmarkDotNet benchmarks and performance documentation ([346d4cd](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/346d4cd14cc3f81b68a285d6b0c591c064eaac58))
* add generator package scaffold with model types and skeleton generator ([01a3c21](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/01a3c2125f7d18a1d669129458aea6ad61a4158f))
* add main package with StateMachine, Transition, Terminal attributes ([961f456](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/961f456f04c8bd214820444afacf072a156d9ca0))
* add ZSM0001/ZSM0002/ZSM0003/ZSM0004 diagnostics and fix concurrent stub XML docs ([3b2a6c4](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/3b2a6c474d4249f9935092c2a25bd8a95c34b9fd))
* emit XML-documented partial method stubs; add guarded machine snapshot test ([b11029c](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/b11029cb2f992c0869bdf76b0f3dae4ab3772b40))
* generator emits concurrent Interlocked.CompareExchange TryFire ([a992302](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a992302e4cc5603ade68022b15f1a94da8623b00))
* generator emits non-concurrent TryFire switch expression ([470be17](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/470be17677299caf5dee0e711c1fa2b64fcbc6ca))
* implement generator attribute parser (Parse method) ([a1c6d53](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/a1c6d53ab5ab52f33c8d6a63bdd620abc3e55ec3))


### Bug Fixes

* add error guard in RegisterSourceOutput, suppress unused constant warnings ([ac5d873](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/ac5d87327546f3f8cd4f5a2b4027029cc79db32c))
* add private modifier to partial bool guard stubs (required by C# compiler) ([d9ce140](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/d9ce14094e75cf4cf8732ccd1b3552c238383942))
* emit compilable partial method declarations in WritePartialStubs ([644df80](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/644df802a40e68bc1d83920e5220656f78949cf5))
* GetEnumMemberName returns null on unresolvable values, pin Verify.SourceGenerators version ([5d93d7b](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/5d93d7b016e7a088e258a5f4bf887c1395c13f29))
* improve GetDiagnostics to capture post-generation compilation errors ([fd0d6c5](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/fd0d6c55e7099234159d938598d9e7c6fd1e810f))
* use FQN type names in generated code; document guard stub semantics ([8ec09f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/8ec09f0909e7c7f834a237e99d15e455f2bb5462))
* use ImmutableArray&lt;T&gt; in StateMachineModel for correct incremental caching; observe CancellationToken in Parse ([b319519](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/b31951947acfa2d1764dac54c5713b01a7b510c7))


### Documentation

* add documentation skeleton and backlog ([7c6521a](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/7c6521a9e4d68e2b9639e3b24e0c58e5e7b20f4b))


### Tests

* add runtime behaviour tests for non-concurrent and concurrent machines ([1fd3c15](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/1fd3c1516923e7c1808bce85961f5a146c97e923))
* scaffold runtime and generator test projects ([d5e3035](https://github.com/ZeroAlloc-Net/ZeroAlloc.StateMachine/commit/d5e3035c4365d0b58eea165be560f9058b0c8c4f))

## Changelog

All notable changes to this project will be documented in this file.

See [Conventional Commits](https://conventionalcommits.org) for commit guidelines.
