## Verified production release — December 18, 2026

`master` is the release branch at candidate `ff6965640567dd5442e31c9ee74c89931e6ca50f`.

Currently verified live production release: `ff6965640567dd5442e31c9ee74c89931e6ca50f`.

The paid pilot still requires Stripe approval and verification of live checkout, signed notifications, and cancellation. [Guarded production deployment](https://github.com/Fullworth-prod/FullWorth/actions/runs/50398944664) and [authenticated API and web smoke test](https://github.com/Fullworth-prod/FullWorth/actions/runs/50399463784).

---

## Promoted candidate and acceptance status — November 10, 2026

`master` is the release branch at candidate `8472e7cbf8efb4aa6ae95968afb39b9a0bf81335`.

Currently verified live production release: `9540b2616841e9794d8f8c07616edcd1e339982c` (last independently verified November 3).

The [release checkpoint](deploy/SUNDAY-RELEASE-CHECKPOINT-20261031.md) records the matching source and integration tree, successful master CI and signed artifact expiry. The promoted candidate still awaits authorized deployment and same-release acceptance. The checklist and template retain 19 `NOT_RUN` cases.

Earlier dated entries record historical evidence.

---

## Final repository handoff — November 4, 2026

Preserved development code candidate: `75df865b787394c7a6a83f24497376a1206b9602` ([#1050](https://github.com/Fullworth-prod/FullWorth/pull/1050)). Explicit types on the seven existing external-auth delegates repair compiled CodeQL binding while preserving handlers/routes/security metadata. All nine source-head checks passed: **3,719 .NET / 769 Node**, zero failed/skipped/backend+offline+Android warnings/errors; full Chromium/WebKit rendered/native-auth/virtual-passkey/MFA and container recovery passed. Source/tested/integrated tree `c3ea4a237a7d7fc5e11bf1900851a463f697576f` matches; files read back exactly and branches retained.

Compiled extractor rows/error notifications are now **0/0**, with a regression guard. Source-only/native extraction remains partial (**4,062 rows / 115 summarized notifications**); contextual consent/dedicated-worker findings remain. [Verified reports and exact evidence](deploy/CANDIDATE-CODEQL-REPORTS.md) preserve these limits.

Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`; last independently verified November 3 served release remains `9540b2616841e9794d8f8c07616edcd1e339982c`. No promotion/deployment. The existing template retains **19 NOT_RUN cases** with planned candidate only and actual fields blank. Provider/private/device/delivery/two-owner/security/nonempty protected recovery/legal launch gates remain in the existing checklist and HUMAN-TODO; no launch approval is inferred. AI/creator stay off; terms proposed. Earlier dated cards below preserve history.

---

## Verified bill-evidence retention checkpoint — November 4, 2026

Verified development runtime candidate: `4bcee5b7a4e23fc09720c32d4e8a905c76c5b122` ([#1047](https://github.com/Fullworth-prod/FullWorth/pull/1047)). Duplicate posting dates that reject cadence now preserve an existing bill's state, timestamps and original transaction links. Existing monthly-candidate currency/account checks and fully covered sparse-history retirement remain; no history repair, reactivation or cancellation claim is inferred.

Final source `c3736869a80043d805675fcf5ae20848a1eea29a`, tested merge `112da0c993702c25f7bc19a01d4cf7571ab33847` and integrated commit share tree `d010d4251baa86f62bdf04317a69ed34447d71f5`. All 15 final-head checks passed, reviews/threads were clear, strict rules/no bypass verified, six files read back exactly and the source branch is retained. Actual CI41892072296 passed **3,719 .NET / 769 Node**, zero failed/skipped/backend+offline warnings/errors. All six relational checks passed, including 38 bank/retention cases (12 new durable cases). Container session/parser/HTTP/no-swap/disposable restore passed; browser/native builds were conditional. [Source and security-report evidence](deploy/BILL-AMBIGUITY-RETENTION-20261104.md) preserves the original ten failures, intermediate one-case policy regression, bounded correction and report limitations.

Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`; last independent November 3 served verification remains `9540b2616841e9794d8f8c07616edcd1e339982c`. No promotion/deployment or new host inspection. The master image artifact remains unexpired through November 8 06:40:09 UTC; intended release still needs separately authorized promotion/deployment and fresh signing/consumer/live durability evidence.

The 16-column template retains **19 NOT_RUN cases**. Only the planned candidate is advanced; actual/served/client/time/receipt fields stay blank. Real private/provider/payroll/subscription/statement, physical-device, actual delivery, two-owner/security, protected nonempty database/original-statements/both-keyring clean-host recovery and qualified legal gates remain open. Candidate reports retain C# extraction errors and known contextual warnings; current alert-queue refresh is unavailable because local browser access is disabled. November 3 queue observations remain historical. AI/creator stay off; terms proposed. Earlier dated cards below preserve history.

---

## Verified worker-message correction and release boundary — November 4, 2026

Verified development runtime candidate: `40aa3c2c0394f36f12cf8b55fab87620b902b06c` ([#1045](https://github.com/Fullworth-prod/FullWorth/pull/1045)). Source `0a8a9a5911e7277677f1e03f7471e267860db40e`, tested merge `9f6111f6951a0ecc248bf80da55faa709d21bd6a` and integrated commit share tree `f96f0e3a3b937f5d7ddfe5c1a7bb3af16cb6d971`. All 10 final-head checks passed under strict rules; reviews/threads were clear, no bypass, source branches retained.

The PWA receiver now requires its exact origin for the existing explicit update command. Actual-source Node VM tests reproduced 9 failures/7 passes before the guard and 16 passes afterward. Final CI passed 3700 .NET/769 Node, zero failed/skipped, with actual Android/container checks. Chromium/WebKit passed 12 new worker scenarios plus the existing regressions: native message metadata, dedicated private-channel separation and 500/501 preservation, exact waiting-worker activation and actual single explicit reload. No timeout, replay or automatic-update policy changed.

[#1044](https://github.com/Fullworth-prod/FullWorth/pull/1044) added compiled C# reports alongside full-source/native diagnostics. Both retain partial extraction (1 compiled error / 116 source errors); no clean security verdict is claimed. Final-source JS retains the dedicated-worker contextual warning; the guarded service-worker warning is absent. C# consent-gate warning remains, with no authentication bypass established. No suppression, alert upload/configuration or access change. See [verified source/report evidence](deploy/WORKER-MESSAGE-BOUNDARIES-20261104.md).

Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`; last independent November 3 read-only served verification remains `9540b2616841e9794d8f8c07616edcd1e339982c`. No promotion/deployment/new host inspection. The older master artifact expires November 8 06:40:09UTC; intended release needs separately authorized promotion/deployment and fresh exact-master signing/consumer proof.

The 16-column template retains 19 NOT_RUN cases: planned candidate only; actual/served/client/time/receipt fields blank. Physical-device rows now explicitly require an observed intended-worker upgrade/one explicit reload/no surprise pre-consent reload. #1033/#1024 and real provider/private bill/subscription/payroll/statement, physical devices, actual receipt, controlled two-owner/document/security, nonempty protected clean-host database/statements/both-keyring recovery and qualified legal acceptance remain open. AI/creator stay off; terms proposed. Older dated current-state cards below are historical.

---

## Verified payday-capacity correction and release checkpoint — November 3, 2026

Verified development runtime candidate: `c12521834346340abd5b812d9553a16837e2a7f6` ([#1041](https://github.com/Fullworth-prod/FullWorth/pull/1041)). Source `c2ac0b0aaf4ebeb01e674ea6991fb74ffd89b77d`, tested merge `65ee9272b06b99c5c06d6eb95b5c69b8469be1e8` and integrated commit share tree `ae43bfe0fc864c63b9380e49990c02f22b992cc3`. All ten final-head checks passed before the normal protected squash merge; reviews/threads were clear, strict rules/no bypass were verified, and the source branch remains present.

New payday requests above the existing 500-owned-active-bill limit now return explicit HTTP422 before bounded reads or financial staging. No partial snapshot or truncated bill list is saved. Saved immutable replay stays available after later bill growth. Monitoring keeps capacity failure observable while continuing independent saved paychecks; pending caller changes survive without being flushed or discarded. The financial allocation/coverage limits are unchanged.

The tests-only source063a8ca8faba45b5fafd2f4e3d30f4d5abb734e4 reproduced HTTP500 at501/750 bills and an adapter range exception in monitoring: [CI41730380265/job126245820811](https://github.com/Fullworth-prod/FullWorth/actions/runs/41730380265/job/126245820811), three failed/3,696 passed/zero skipped. Corrected [CI41731055480](https://github.com/Fullworth-prod/FullWorth/actions/runs/41731055480) passed **3,700 .NET/753 Node**, zero failed/skipped/backend+offline warnings/errors, including seven capacity/ownership/replay/monitoring/caller-state cases. Actual Redis/Web-BFF session, signature/context refusal, HTTP/parser/no-swap and disposable encrypted restore passed. Browser/native builds were conditional for this backend-only diff; retain #1039's separate Web/native evidence without relabeling it as a new run.

Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`; the last independent November3 read-only production verifier passed on served `9540b2616841e9794d8f8c07616edcd1e339982c`. No new host inspection or runtime mutation accompanied this capacity fix. This candidate is not promoted/deployed. The older master artifact expires November8 06:40:09UTC; any separately authorized future promotion needs fresh exact-master CI/artifacts and signed publisher/consumer execution.

The sixteen-column evidence template retains **nineteen NOT_RUN cases**. Only its planned candidate_commit is advanced to c125218; actual/served/client/time/receipt fields remain blank. #1033/#1024 and real provider/private bill/subscription/payroll, physical devices, actual delivery, controlled two-owner/document/security, current nonempty database/statements/both-keyring protected clean-host recovery and qualified legal acceptance remain open. Development CodeQL is unscanned; the existing default workflow UI has no manual Run control. No scan configuration/grant was changed. CI/disposable recovery is not real acceptance.

This metadata handoff preserves prior dated history and the complete goal. No master promotion/deployment, spending/activation, new access/credentials, private financial export, destructive recovery or branch deletion. AI/creator stay off and terms proposed. Earlier identities and pending source statements below are historical.

---

## Verified planning fix and release checkpoint — November 3, 2026

Verified development runtime candidate: `b56d9f62780c41d0f63d6113c0849ae4e02e3386` ([#1039](https://github.com/Fullworth-prod/FullWorth/pull/1039)). Exact source `dd083f1f5b0639f1ee604555e7d1f38b3f40e323`, tested merge `ee2be5e5fab67cd8e63c0c032cb9ac385f445f47` and integrated commit share tree `3984fc0386680dd2bc4b0aaf13fc00e54c20a6ee`. All eighteen final-head checks passed before the normal protected squash merge; reviews/threads and active strict rules were checked, and the source branch is retained.

Raw unsupported Unicode currency aliases are now refused before casing or financial arithmetic in planning, allocations, change-watch and new alerts. ASCII case/whitespace compatibility and immutable saved-plan replay/history remain intact. Unsupported units display Currency unavailable / Moneda no disponible and Needs review / Necesita revisión; no FX, retrospective retagging or financial-history repair is performed. Previously canonicalized history requires independent original evidence for any correction.

Preserved master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`. A fresh November3 read-only production verifier passed configuration, permissions, integrity, exposure, runtime identity and public API/Web readiness on served `9540b2616841e9794d8f8c07616edcd1e339982c`. The development candidate is not promoted or deployed.

The verified source evidence and exact remaining actions are in the [current release checkpoint](deploy/SUNDAY-RELEASE-CHECKPOINT-20261031.md). The evidence template now has sixteen columns and **nineteen NOT_RUN cases**, including explicit PAYROLL-PLAN acceptance (#293). Its candidate_commit is prefilled only as the planned b56d9f6 target; served/client identities, observed UTC, actual result and protected receipts remain blank. A planned candidate is not a deployment observation. Private/provider/device cases require their existing authorization and prerequisites; no source/CI result fills a real acceptance row.

#1033 remains open for actual newly signed master publisher/consumer execution; #1024 remains open for separately authorized intended-release image/OCI, manager/kernel zero-swap and readiness evidence. Real provider/private bill/subscription/payroll facts, physical Android/iPhone, actual alert receipt, controlled two-owner/document/security, current nonempty database/original-statements/both-keyring protected clean-host recovery and qualified legal review remain open. Disposable encrypted CI restore is not that real recovery. #1036 remains CLOSED as already integrated with its recorded merged=false timeout anomaly; do not relabel it as a normal PR merge or replay it.

No master promotion, deployment, host restart/reload, new access/credentials, spending, paid activation, private financial export, destructive recovery or branch deletion occurred. Gated AI/creator features stay off and creator terms stay proposed. Earlier dated cards below retain history; this checkpoint supersedes their older identities, counts and pending source-validation statements.

---

## Verified source checkpoint; release acceptance remains open — November 2, 2026

`master` is the release branch at candidate `b424cd9c08d612d9eadef57839f0dca8c81f2841`.

Currently verified live production release: `9540b2616841e9794d8f8c07616edcd1e339982c` (last independent November 1 read; not newly inspected).

Verified development runtime candidate: `e0821b2ea78c5cf066d45de815a7715605181677`. Latest source `16acd439279b1fa30adee73722a6d9935e6a1a74`, tested merge `15d1e74548b673e99b47845fb4a108c27196dd0c` and integrated source share tree `f83d5c06a1b9eb9c010466e8859ec9c2c415222f`. [#1034](https://github.com/Fullworth-prod/FullWorth/pull/1034) and [#1035](https://github.com/Fullworth-prod/FullWorth/pull/1035) merged normally after their current four required checks, clear reviews/threads and strict rules. Their backup-client/Redis pins passed actual disposable restore and Web-session compatibility; the runtime database remains PostgreSQL 17. This candidate is not promoted or deployed.

#1036 is CLOSED as already integrated at `73a803bbdadbe3644a7bd0119a7e988c2b0537ea`, with its GitHub `merged=false` timeout anomaly explicitly retained; no merge replay or fabricated merged event. #1037's existing-token governance correction is integrated. #1031/#1032 auth-startup corrections are integrated and #1027 is closed for the demonstrated source defect; the original uncaptured failing-state attribution remains limited.

Latest [CI41518745341](https://github.com/Fullworth-prod/FullWorth/actions/runs/41518745341) passed 3,665 .NET/753 Node, zero failed/skipped and zero backend/offline warnings/errors, twelve signature-policy tests, five CI refusal contexts, actual Redis/Web-BFF compatibility and disposable encrypted restore. Browser/native-build steps were conditional for this backup-only diff; full Chromium/WebKit/native-auth/virtual-passkey and actual Android evidence is separately recorded on #1035 source `31ce5ac4`, [CI41515313517](https://github.com/Fullworth-prod/FullWorth/actions/runs/41515313517). No new APK/IPA packaging or physical-device acceptance is claimed.

These are source checkpoints, not completion of #934's broad R1–R8/device/provider acceptance. All three implemented theme pairs remain selected; no concept choice, cosmetic redesign or speculative feature is pending here. #1033 stays open until a newly produced master executes the shared signed publisher/consumer gate. #1024 stays open for separately authorized intended-release live image/annotation, manager/kernel zero-swap and readiness proof. Provider/private expected-bill/subscription/payroll facts, physical Android/iPhone, actual alert receipt, controlled same-release security/document checks, nonempty database/original-statements/both-keyring protected clean-host recovery and qualified legal review remain open. The sixteen-column evidence template has eighteen NOT_RUN rows; no source/fixture result fills a real acceptance row.

Use the [current release checkpoint](deploy/SUNDAY-RELEASE-CHECKPOINT-20261031.md) and the existing testing checklist/evidence template. No master promotion, deployment, production restart/reload/runtime change, new credential/grant, spending/activation, private financial export, destructive recovery, branch deletion or other-thread work occurred. Gated AI/creator features stay off and creator terms remain proposed. Test readiness is not launch approval.

Earlier dated cards below preserve history; the current identities and evidence above supersede older pending/master/live/tool-access statements.

---

## Release verification correction — November 2, 2026

Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`; last independently verified live remains `9540b2616841e9794d8f8c07616edcd1e339982c`. No new live inspection or deployment occurred in this continuation. Auth correction baseline `6e739bc6026c45140552c6609863a3fa3799b848` contains the completed #1031/#1032 auth corrections; #1027 is closed for that demonstrated startup defect. Earlier pending-auth cards below are historical.

#1033 is a reproduced release blocker: the old deployment consumer requests unversioned SPDX while the actual signed predicate is SPDX 2.3. Proposed shared consumer now enforces six cryptographic verifications, exact SHA/master/CI signer/hosted runner, immutable repository/owner IDs and selected push run/attempt; supplied UTF-8/unambiguous SPDX content must equal its signed predicate, and image config/tag must match the intended release. The same consumer runs after signing and before master artifact publication. It retains exact successful-master CI selection, existing target approval, signatures and runtime gates.

Executed locally: twelve synthetic policy/transport tests passed. Separately, official checksum-verified GitHub CLI 2.103.3 verified all six actual signatures from public artifact13073795897 using downloaded public bundles and the shared consumer policy. Every signed SBOM matched its supplied document and all three embedded revisions matched master. ZIP SHA256 `94a86b473b2d85ca2c396a8c6935b8763e77ba7f454c56027e4731c3a59fccba`; expiry November8 06:40:09UTC. Offline public-bundle transport is explicitly distinct from deployment's online repository lookup. Protected final-head CI/integration and a future newly signed master publisher/consumer execution remain required; #1033 stays open.

Repository-governance run41501154849 failed on HTTP403 reading unauthenticated public rulesets. #1037 is now integrated in development as30a9952f1b8a04aa5f380d33fc751560300e7004 after all five checks passed, with source/tested/integrated treef6102f103923069db2673c98522aba0c2acbea21 matching. Actual authenticated governance41508052055 passed using existing Contents-read/Metadata-read permissions, and existing failure predicates/denied-access regression passed; no new grant or fallback. Exact historical403 cause remains unproven because its headers were not captured. Main exact-master CI41281607324 remains successful, and four CodeQL analyses passed; do not call every current master check green. Connected GitHub read of active ruleset24230011 confirms strict four checks, PR requirement, thread resolution and no bypass. Diagnose the HTTP failure without new grants or weakening governance; no unchanged rerun was triggered.

#1024 remains open until separately authorized deployment proves intended image identity, durable OCI annotation, manager/kernel zero-swap and readiness. Real provider/private expected bills/merchant/payroll, physical Android/iPhone, actual alert delivery, two-owner/privacy, current nonempty database/statements/both-keyring clean-host recovery and qualified legal acceptance remain separate. Keep gated AI/creator off and terms proposed. No production mutation, master promotion, new access, spending, private export, destructive recovery or branch deletion.

---

## Adjacent native-auth startup reproduction — November 1, 2026

On unchanged adjacent application pages, #1032 source `56c204f1538b3edc64a4efebce9aaabc8c7802b2` [CI41285330965/container124785360770](https://github.com/Fullworth-prod/FullWorth/actions/runs/41285330965/job/124785360770) produced all six counterexamples: registration, password-recovery request and password reset in Chromium/WebKit. Entered fields were matching/native-valid before the real framework startup and cleared/invalid afterward; antiforgery remained present, and submissions stayed zero. Registration's required consent was among the lost fields. No registration, mail or password reset occurred. The step failed before the long rendered suite as intended; do not rerun that unchanged failing head.

The proposed correction extends the already verified native-login static-rendering attribute to these three native POST pages. Existing HTTP handlers, validation, antiforgery, owner/account controls, consent requirements and one-use recovery proofs are unchanged. Corrected final-head six-case/runtime/full-auth execution is pending; source changes are not a PASS. No actual reset link, customer password, private document or provider access is used.

---

## Verified login-startup correction in development — November 1, 2026

[#1031](https://github.com/Fullworth-prod/FullWorth/pull/1031) merged as `291ca6c17ebb2cd17d2926dfc982f546d39b057a`. Source `2fc844f3b9440d90e4c13be359dbadeb575e75fa`, tested `cf133aa47946be041db5b23306c5d8d3a064bec3` and integrated tree `bc76022b808a99eb671ec227d8906baadc77dc91` match. All five final-head checks passed: main41284071141, pinned browser41284071267 and dependency41284071133. Actual3,665 .NET/753 Node, zero failed/skipped/backend+offline warnings/errors. The controlled Chromium/WebKit startup tests preserve entered email/password/remember-me, exercise completed appearance changes, refuse invalid native input and observe exactly one valid proof/CSRF-bearing native transport. The original full real disposable API/virtual-passkey/MFA-code+passkey/removal flow passed unchanged, including the previously failing later-password stage. No increased waits/timeouts, credential persistence or automatic write replay.

Full rendered suites and container no-swap reload/HTTP/parser/containment plus disposable encrypted restore79c0ef70f6bcaef6721e03a53921183fd9ff34e77c6c747ee6d53ce151fc9ab3 passed. No new financial PostgreSQL or native packaging execution is claimed for this Web change. Visual artifact13073879482 was downloaded/hash-verified: SHA256 `1e467fa8857e52c054ff86963ad79fd116bab1f47eb24f73aee0196cb6eca5df`; responsive672/0 per engine and theme354geometry/108state/12menu per engine, no layoutIssues/errors. Desktop login and390px two-factor screenshots inspected. All30 WebKit capture-only CSP denials matched verified Playwright empty-rule style insertions; application policy remained enforced. Physical safe-area/device and real provider/recovery/legal acceptance remain open.

Source branch retained; current strict four required Actions checks, zero required approvals, empty reviews/threads and no auto-delete verified. Master remains `b424cd9c08d612d9eadef57839f0dca8c81f2841`, independently verified live remains `9540b2616841e9794d8f8c07616edcd1e339982c`. This development fix is not deployed or included in the frozen master. #1024 remains open for authorized durable live verification. #1027's historical failure lacks its original form snapshot; the demonstrated mechanism is fixed, exact historical attribution remains limited.

Next independent source investigation: native registration and password-recovery forms still use interactive routing. A six-case Chromium/WebKit real-startup hold probes their entered fields and registration consent before/after hydration, without any POST, registration, mail delivery or password reset. Its actual result is pending; do not claim those adjacent forms fixed. The new guarded step runs before the long rendered-page suite for prompt failure evidence and preserves every existing auth/visual/recovery gate.

No deployment/master promotion, production reload/restart/resource change, spending/activation, credentials/grants/settings, private financial export, destructive recovery, branch deletion, other-thread messages or hourly automation. Existing real evidence gates remain open; creator/gated AI off and terms proposed. Prior dated cards below are historical.

---

## Active issue-cleanup and merged-release checkpoint — November 1, 2026

`master` is the release branch at candidate `b424cd9c08d612d9eadef57839f0dca8c81f2841`.

Currently verified live production release: `9540b2616841e9794d8f8c07616edcd1e339982c` (fresh read-only November1 verification; master is not deployed).

The owner merged [#1029](https://github.com/Fullworth-prod/FullWorth/pull/1029); source development `2218fec6a29f3c58c0009a0a274c37bc6f2c2b34`, tested promotion `40d55590fac80e4955a2f07a7628d54756d88ecb` and integrated master share tree `4b4e74699fbc6d34bf4ad040d5ca5d49f99a278d`. Exact-master [CI41281607324](https://github.com/Fullworth-prod/FullWorth/actions/runs/41281607324) and all eight observed checks passed, including four CodeQL analyses. Actual backend: 3,665 .NET and 753 Node cases, zero failed/skipped; backend/offline builds zero warnings/errors. API/parser/Web no-swap persistence across disposable systemd reload and disposable encrypted restore `8effbb74656dfdcb0663c2f699f5e3a444c6f228ef58a33d2f2b233aa4769908` passed. Rendered visual/passkey steps were conditional and skipped on this master push; earlier PR/browser evidence is separate.

Production image artifact13073795897 was downloaded and its ZIP SHA256 `94a86b473b2d85ca2c396a8c6935b8763e77ba7f454c56027e4731c3a59fccba` matched GitHub metadata. Exactly three image tars and three SPDX documents were present. All three manifest-referenced image configs identify master `b424cd9c08d612d9eadef57839f0dca8c81f2841`; tar hashes match published SBOM/provenance subjects. Artifact expires November8 at06:40:09UTC. Signature/provenance/SPDX cryptographic verification remains required by the guarded deployment workflow; byte hashes and published attestation records are not that verification.

New [#1031](https://github.com/Fullworth-prod/FullWorth/pull/1031) investigates [#1027](https://github.com/Fullworth-prod/FullWorth/issues/1027). On unchanged application source, [run41282814390/job124778013121](https://github.com/Fullworth-prod/FullWorth/actions/runs/41282814390/job/124778013121) held the real Blazor startup script, entered valid native fields, then released hydration. Email/password/remember-me changed from matching/valid to cleared/invalid, with zero login submissions. This demonstrates a mechanism for the prior no-response timeout; the original failing state was not captured, so its exact historical cause remains unproven. The proposed correction renders the cookie-login page statically and hydrates appearance controls independently, following [the framework's documented auth-page pattern](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0#static-ssr-pages-in-an-interactive-app). Corrected Chromium/WebKit preservation, native validation/one-submission and full virtual-passkey results are pending. No increased waits/timeouts, atomic test-only login workaround, assertion relaxation or write replay.

[#1030](https://github.com/Fullworth-prod/FullWorth/pull/1030) merged as `0823e1a1ecbdf2a33e9f63719461272157eca466` after all four required final-head checks, empty reviews/threads and source/tested/integrated tree `1d27d45b9d2d8c66fcfc35dcdd7ad1f8f9b65bc5` matched. It adds proposed Plaid cost controls and explicitly unverified screenshot rates only; no provider setting or spending changed.

Fresh read-only production verification passed on the older live release above. No deployment, production reload/restart, resource mutation, runtime upgrade, new grant/credential, spending, activation, financial export, destructive recovery, branch deletion or hourly automation occurred. #1024 stays open for durable intended-release live identity, annotations, manager/kernel limits and readiness. Browser tooling is available; a separate Cloud Work chat is not a technical prerequisite and none was created or messaged. A master merge does not authorize deployment or private recovery. Existing nonempty real-statement/database/both-keyring clean-host, provider/private expected-bill/payroll/merchant, physical-device, actual delivery, two-owner/privacy/security and qualified legal acceptance remain open. Keep creator/gated AI off and terms proposed.

The active goal is **FIX NEW ISSUES AND FINISH RELEASE PREPARATION**. Preserve this candidate and original evidence; continue demonstrated source fixes and protected development integration. Older dated cards below are historical.

---

## Verified development correction after promotion — October 31, 2026

Development runtime `ca848ad1e61f72a1408b7d87d4d656dbcd9dacec` includes [#1026](https://github.com/Fullworth-prod/FullWorth/pull/1026): explicit OCI zero-swap properties for the three services already configured with equal memory/memswap limits. The isolated runtime regression verified manager/kernel zero for API/parser/Web before and after an actual systemd reload, unchanged processes and parser readiness. No global host drop-in or weakened resource/readiness rule. Source `9cfaa61e5b71822ef0a72b58eab8ce32979ded93`, tested `2e8c6661b00a01434f5affc534eafbdb627ca4e2` and integrated tree `146aa3a0242c0fa353306214ae0c5c69ed843eb0` match; all five final-head checks passed. [Main41234428815](https://github.com/Fullworth-prod/FullWorth/actions/runs/41234428815) executed3,665 .NET/753 Node with zero failed/skipped; backend/offline/actual Android builds0warnings/errors. Full rendered/pinned Chromium/WebKit, virtual-passkey and disposable encrypted restore passed. No financial PostgreSQL workflow was triggered by this operational/test scope; earlier financial evidence remains separately scoped.

The prior human approval applies to master `ccdb0cc6be4ae649c0292d2e1bf0a2a97bd71cb4`; this additional configuration has not been promoted or deployed. Live `9540b2616841e9794d8f8c07616edcd1e339982c` is freshly verified healthy after aligning its existing scope manager properties to the already configured zero without restart. [#1024](https://github.com/Fullworth-prod/FullWorth/issues/1024) stays open until durable same-release live verification. [#1027](https://github.com/Fullworth-prod/FullWorth/issues/1027) records an earlier isolated passkey timeout that did not reproduce on the corrected head; diagnostics preserve the original assertions/submission/timeout, and no root-cause fix is claimed.

Use the updated [Sunday checklist](deploy/SUNDAY-TESTING-20261101.md), [release checkpoint](deploy/SUNDAY-RELEASE-CHECKPOINT-20261031.md) and [conditional proposal](deploy/SUNDAY-DEPLOYMENT-PROPOSAL-20261101.md). The new development correction needs a distinct promotion decision. Existing master Android artifact remains a separately identified client build; no physical/device/provider/current real recovery/legal acceptance is inferred. No new credential/access, spending, private export, activation, destructive recovery or hourly automation. Older dated cards below preserve earlier source/approval states.

---

## Approved Sunday promotion and verified live preflight — October 31, 2026

`master` is the release branch at candidate `ccdb0cc6be4ae649c0292d2e1bf0a2a97bd71cb4`.

Currently verified live production release: `9540b2616841e9794d8f8c07616edcd1e339982c` (fresh October31 host verification; approved new candidate not deployed).

The preserved runtime candidate `bb0cdd70abc80f82afae6bd193a5b7549f3bcf56` is promoted through [#1023](https://github.com/Fullworth-prod/FullWorth/pull/1023) to master `ccdb0cc6be4ae649c0292d2e1bf0a2a97bd71cb4`. Human approval covers the existing guarded deployment after its prerequisites; it is already received. All 23 final PR-head checks passed. Source/tested/integrated tree `8799ac7c7b50a856f01fb5f622e929e0046ca495` matches. Exact-master [CI41166392224](https://github.com/Fullworth-prod/FullWorth/actions/runs/41166392224) passed 3,665 .NET/753 Node tests, zero failed/skipped, and backend/offline builds reported zero warnings/errors. All 14 observed master check-runs passed, including four CodeQL analyses and native packaging/emulator/simulator checks.

Production is freshly verified on `9540b2616841e9794d8f8c07616edcd1e339982c`, not the new master. A parser swap-boundary drift was repaired without restart; full production and automated beta-host verifiers now pass. [#1024](https://github.com/Fullworth-prod/FullWorth/issues/1024) remains open for recurrence/root-cause follow-up. Guarded deployment has not been dispatched: the connector has no dispatch capability, local browser use is disabled, and a separate Cloud Work task choice is pending. No new access is needed or authorized by this record.

Use the [current release evidence and next checkpoint](deploy/SUNDAY-RELEASE-CHECKPOINT-20261031.md), [Sunday checklist](deploy/SUNDAY-TESTING-20261101.md) and private evidence template. Fresh master Android artifact13029368725 is downloaded and hash-verified; it does not certify a physical device or the older served API. Real provider/private-fact/device/delivery/two-owner/document/recovery/legal acceptance remains open. No deployment, private financial export, new credential, activation or destructive recovery occurred. Older dated cards below are historical.

---

## Verified upload recovery candidate — October 30, 2026

Latest runtime candidate in development: `bb0cdd70abc80f82afae6bd193a5b7549f3bcf56` ([#1020](https://github.com/Fullworth-prod/FullWorth/pull/1020)). This supersedes the older candidate card below; the Sunday goal remains active and prior history is preserved.

Two actual SDK regressions on unchanged production source proved original-file deletion after metadata persistence plus acknowledgement failure/cancellation (run41013048107:2 failed/3,659 passed). The correction preserves originals after uncertain save outcomes, detaches only the candidate and rethrows without save replay or false success. Owner account deletion includes finalized unreferenced originals in its existing quarantine lifecycle; invalid/temp/nested/link entries refuse enumeration. Failed uncommitted originals can remain until controlled account erasure. No timed orphan deletion or real account erasure occurred.

Final source `00eac25bd3be7c222edfc5a42f8b8b46ec0963aa`, tested `6b860dbbd7127b4666576c3b8964a330be1b7b98` and integrated tree `be480f9e58bd93eb52589abb293b2b2ecb720c04` verified. All10 checks passed; [main run41013942600](https://github.com/Fullworth-prod/FullWorth/actions/runs/41013942600) executed3,665 .NET/753 Node with zero failures/skips and zero backend/offline build warnings/errors. All six scoped PostgreSQL checks passed. Container HTTP/parser/security/disposable backup/restore checks passed; this is not real recovery acceptance. Android job was conditional for server scope; no new native artifact is claimed. Strict rules, empty reviews/threads and disabled auto-delete were checked; no bypass. Native client artifacts from #1018 remain separately identified and do not certify this server revision.

[Sunday checklist](deploy/SUNDAY-TESTING-20261101.md) now includes interrupted-upload readback and retention limits. All source reviews remain scoped evidence: bank one-time completion/ownership; discovery sparse/conflicting currency preservation; independent subscription facts; upload ownership/status; refresh-family replay protection. Real provider/private expected bills/payroll/merchant/device/delivery/two-owner/document/privacy/current nonempty both-keyring recovery/legal gates remain open. Gated AI/creator stay off; cleanup unauthorized. Master9540b2616841e9794d8f8c07616edcd1e339982c remains unchanged; its separately recorded deployment has not been freshly host-confirmed. No deployment/promotion/access/account/spending/private export occurred. Candidate availability still requires the separate guarded proposal and approval; integration is not deployment.

---

## Sunday candidate checkpoint — October 29, 2026

The active objective is **FULLWORTH — READY FOR SUNDAY TESTING**, for November 1. This supersedes older active-goal wording below; earlier checkpoints remain historical.

Verified runtime candidate: `c07c5b739487252fdd17282690c6ab8c70257760` in development. [#1017](https://github.com/Fullworth-prod/FullWorth/pull/1017) qualifies yearly statement estimates from owned complete consecutive monthly coverage, usable same currency and matching deterministic math, and orders native detail by billing period. [#1018](https://github.com/Fullworth-prod/FullWorth/pull/1018) rejects malformed native detail snapshots and qualifies unsupported historical explanation estimates while preserving original saved words and raw history. Missing evidence stays unavailable; monitoring does not establish merchant renewal.

#1018 source `2e04866bbcce4d490a00d0d889a2d054a28fbc69`, tested merge candidate `891afab79f5480d52e12b3165741a25e4ffc71df` and integrated runtime tree `a1bdbfbf7dfd9a101c3f203d93a322ef5b7a569c` were verified. All 12 checks passed, including required backend/Android/container/dependency checks, Chromium/WebKit regression, APK/emulator, iOS simulator and unsigned device packaging. [Main run](https://github.com/Fullworth-prod/FullWorth/actions/runs/40843332700) executed 3,659 .NET and 753 Node tests, zero failures/skips; backend/offline builds reported zero warnings/errors. These are overlapping synthetic scopes, not real provider, physical-device or production recovery acceptance. Branch protection remained active, review threads empty and branch auto-deletion disabled.

Fresh repository master: `9540b2616841e9794d8f8c07616edcd1e339982c`. The same separately recorded deployed release has **not** been freshly confirmed from the host in this pass. No deployment or master promotion occurred. A candidate in development is not a served release.

Use [the Sunday checklist](deploy/SUNDAY-TESTING-20261101.md), [private evidence template](deploy/SUNDAY-EVIDENCE-TEMPLATE-20261101.csv) and [separate deployment proposal](deploy/SUNDAY-DEPLOYMENT-PROPOSAL-20261101.md). Candidate availability and remaining journey review must be resolved before calling the entire package ready. Keep real provider/expected-bill/merchant/payroll/device/delivery/two-owner/document/privacy/recovery/legal gates open (#972, #912, #762, #970, #293, #251, #258, #291, #669). Record results privately; no credentials or financial records in public GitHub. Creator/gated AI remain off; cleanup #245 remains unauthorized. Earlier source fixes are completed engineering, not substitutes for external acceptance.

---

## Verified native and browser runtime checkpoint — 2026-10-29 UTC

**Latest verified runtime in development:** `07832c84abf6ee6b7b9a3f35a67322f646b5e63e` ([#1015](https://github.com/Fullworth-prod/FullWorth/pull/1015)), following [#1013](https://github.com/Fullworth-prod/FullWorth/pull/1013) and [#1014](https://github.com/Fullworth-prod/FullWorth/pull/1014). This also includes completed #1010 explicit PWA recovery, #1011 neutral account reads/rate-limit priority and #1012 raw currency safeguards. Master remains `9540b2616841e9794d8f8c07616edcd1e339982c`; the separately recorded deployed release is also9540. No fresh production host inspection, deployment or master promotion occurred. The complete 3,903-character milestones0–8 goal remains active.

**Completed engineering:** native Overview distinguishes known amounts from monthly rates, withholds incomplete annual projections and rejects invalid bill snapshots. Native alerts require confirmed usable snapshots and declared empty204 write receipts; uncertain dismissals ask for a refresh before retry. The native Bills list uses the same known-positive-amount/currency basis and preserves valid changes and separate units. APK/simulator path filters now cover native Services/ViewModels on PR and existing master-push events without changing branch filters, permissions, signing isolation or jobs.

**Executed final-head evidence:** #1013 passed all13 checks (3,567 .NET/748 Node); #1014 all11 (3,597/748); #1015 all13 (3,611/753). Zero failed/skipped and zero backend/offline/actual Android build warnings/errors. Source/tested/integrated trees match and branches remain present. Applicable Hosted Link relational, container HTTP/parser/security/disposable restore, APK/emulator and iOS simulator/unsigned device checks passed. These scopes overlap and are not additive. Local native73 and packaging-path5 cases supplement SDK evidence. Native-scope Web-rendered steps were conditional; last full browser follow-up is #1011. Exact sources, trees, run/job IDs and limits are in [the cleanup audit](deploy/MILESTONE-CLEANUP-AUDIT-20261027.md).

**Next demonstrated source fix:** native statement-detail property probes reproduce late historical detection displacing newer billing coverage and unsupported quarterly/unknown-unit yearly displays. One monthly control passes; three controlled pre-fix cases fail. Web already orders coverage periods, but both detail UIs display stored annualized values directly. Verify API/consumer cases, then qualify each annual basis from owned statement coverage/units/math and align native chronology. No implementation or full-page/provider acceptance is claimed for this next checkpoint.

**Acceptance remains open:** #972/#912 owner/provider Link visibility/recovery; #762 private expected-bill/import/original-unit evidence; #970 consented supported merchant access/renewal/prepaid facts; #293 actual payroll; #251/#258 physical installed Android/iPhone; actual alert receipt and same-release two-owner/document/privacy/security/current nonempty real-statement/database/both-keyring clean-host/protected-backup/deletion-denial/qualified legal gates (#291/#669). Prior separate-runner recovery is partial, not absent. #245 cleanup stays unauthorized/off. MAUI retirement awaits parity/support and a deliberate decision; Financial Home expansion awaits MV-01–MV-06 evidence. Allthree light/dark pairs are implemented. Creator features remain default-off and terms proposed.

This handoff needs its own current protected checks; it does not predeclare its own merge. Earlier heads/pending notes below are preserved as history. No spending/paid activation, new credentials/grants, account/secret changes, outreach/payouts/cancellations, private financial export, destructive operation, other-thread message or hourly automation.

---

## Verified runtime checkpoint — 2026-10-29 UTC

**Runtime integrated in development:** `0c89f56b76f345607d193cb99fb2e791bc0e5704` ([#1007](https://github.com/Fullworth-prod/FullWorth/pull/1007)), following [#1006](https://github.com/Fullworth-prod/FullWorth/pull/1006) source-excerpt boundaries and [#1008](https://github.com/Fullworth-prod/FullWorth/pull/1008) account-export envelopes. Master and the last separately recorded deployment remain `9540b2616841e9794d8f8c07616edcd1e339982c`; this continuation did not inspect or deploy the production host. The complete milestones 0–8 goal remains active.

**Verified behavior:** privacy failures preserve uncertainty unless operation, status and the current declared API receipt agree; explicit PWA update attempts release their listener/timer so a later activation cannot reload after timeout/failure. Export downloads require the current API 1.1 envelope while preserving valid empty accounts and exact bytes. AI excerpts require complete source boundaries; AI stays off. Disposable passkey acceptance enters current-owner proof atomically and distinguishes retained-region success from a replacement region's current empty-key readback.

**Final evidence:** #1007 source `f4ddfb70ddd56f3f3d5ad43889be03182f319108`, tested `2ce79a61f5263928bb01de27d5a86f22d949f11c` and integrated tree `73414e6bafc1c84d7ef5c96dd788ac0d92f50f5b` match. All five checks passed: 3,507 .NET and 663 Node tests, zero failed/skipped; backend/offline and actual Android builds reported zero warnings/errors. Pinned Chromium/WebKit each passed 94 privacy and 9 passkey-fixture cases. Full rendered EN/ES, three theme pairs, responsive/ARIA/recovery pages, virtual passkey, HTTP/parser/secret/cgroup and disposable encrypted restore checks passed. Counts overlap and are not additive. Details and exact evidence are in [the cleanup audit](deploy/MILESTONE-CLEANUP-AUDIT-20261027.md).

**Acceptance remains open:** owner/provider/expected-bill/payroll evidence (#972/#912/#762/#970/#293), physical Android/iPhone (#251/#258), actual alert receipt, same-release two-owner/document/privacy/security, current nonempty real-statement/database/both-keyring clean-host/protected-backup and qualified legal acceptance (#291/#669). Prior separate-runner recovery is partial, not absent. Synthetic CI does not complete these gates. #245 cleanup stays off; MAUI retirement and Financial Home expansion remain deferred for parity/support and MV-01–MV-06 evidence respectively. All three light/dark theme pairs are implemented; older unselected-concept notes below are history.

Next: preserve this verified runtime checkpoint, complete this documentation change's own gates, then continue the highest-priority independently reproducible source work. External acceptance needs its recorded prerequisite; no deployment/master promotion, spending/activation, new grants/secrets/account changes, private export, outreach, destructive action or hourly automation is authorized. Creator features stay default-off and terms proposed. Earlier dated heads/pending checklists below are historical and do not override this checkpoint.

---

## Verified source-evidence and privacy continuation — 2026-10-28 UTC

**Current verified development:** `a161376fb9f712d332e5a166ee198a67f32d9edc`. Master remains `9540b2616841e9794d8f8c07616edcd1e339982c`; the last separately recorded deployment is also9540, not a fresh host inspection. This continuation did not deploy or promote. The complete milestones0–8 autonomous goal remains active.

**Completed and verified in development:** [#1002](https://github.com/Fullworth-prod/FullWorth/pull/1002) rejects unknown/noncurrency AI units and currency excerpts cropped from larger source tokens; [#1003](https://github.com/Fullworth-prod/FullWorth/pull/1003) refuses privacy proof/token redirects and invalid token envelopes; [#1004](https://github.com/Fullworth-prod/FullWorth/pull/1004) binds monetary evidence to complete signed source amounts and checks raw ASCII currency codes before casing in both parsing paths. No model/provider was called or AI enabled. Genuine amounts, incomplete-evidence review, ownership and existing financial safeguards remain.

**Final runtime evidence:** #1004 source `43d8343a4c6a7882b8d218ad3b9e783a642de989`, tested `0021956657501babe2045992a656c56b25ddf88f`, integrated tree `1f8580ce5b17948c4574c2073dacd7ae80014dc4` match. All10 checks passed; actual3,215 .NET and434 Node cases, zero failed/skipped/backend/offline build warnings/errors. Bank26+12focused; Hosted53 plus22focused/12synthetic-provider recovery; monitoring124; confirmation118; subscription17+51focused passed. Counts overlap the full suite and are not additive. Container HTTP/PDF/OCR/cgroup/secret and disposable encrypted restore passed. #1004 native/browser steps were conditional; fresh UI/native evidence is #1003, not physical-device acceptance.

**Privacy/UI evidence:** #1003 source0d6ba4bde24a29d09b9778167c112b2de82a5cb7, testede289bf7609a259c0ed179b562e8ebc9f3813f93f and integratede92f4768822b662e083bf78c7779654dd09320de share tree09d045aae7c350189ad2336871f89788bab6bfd7. All5 checks passed:3,100 .NET/434 Node; actual Android build zero warnings/errors;59 privacy HTTP cases per pinned Chromium/WebKit and existing browser suites; rendered privacy/cancellation/synthetic download,2392/2422 theme assertions,354 geometry/108 state/12 menu cases per engine,12 EN/ES recovery pages and virtual passkey passed. Artifact12843299724 SHA256c3287af5ce3647ec842ac4f0f2b1c898f4bde4787ee5f8ddba862056af0ed2b9 verified; three privacy screens inspected.21 bounded performance samples:10 Chromium shifts0, Bills0.00184,10 WebKit unsupported/null; no duplicate CSS/raw URLs/UUIDs. This is not a zero-shift, field performance or device claim.

All exact changed-file readbacks, tested/integrated trees, strict ruleset24230011 (four required Actions checks, zero required approvals, resolved threads, no bypass), empty reviews/threads and retained branches were verified before/after integration. Prior prepared/failed/pending-head notes below are history. This handoff requires its own final-head checks; it does not predeclare its own integration.

**Implemented, awaiting external acceptance:** keep #972/#912 provider completion/visibility and failure/unknown-commit recovery, #762 private expected-bill/import/history evidence, #970 consented supported merchant renewal/access/prepaid evidence, #293 posted payroll/provider acceptance, #251/#258 physical installed apps and #291/#669 same-release two-owner/document/export/delete/delivery/security/current recovery/protected-backup/legal gates open. CI fixtures do not replace them. Prior separate-runner recovery evidence remains partial; do not call all recovery wholly missing or complete from disposable fixtures. No real private export, new grant/credential or automatic expired-key renewal.

**Deferred:** #245 branch-cleanup activation/deletion remains off and unauthorized; MAUI retirement needs parity/support decisions; Financial Home MV01–MV06 value/economics acceptance and milestones9–12 remain separate. Creator features remain default-off and terms proposed.

**Next source checkpoint:** continue evidence-backed milestone work, including date/account/string excerpt-boundary review and alert/session partial-failure journeys. These are audit targets, not newly proven bugs. Retain the small Bills lab layout observation for reproduction before any rewrite. No speculative features, repeated blocker rediscovery, deployment, spending, paid activation, merchant outreach/payouts, private financial exports, destructive operations or other-thread messages.

---

# Current verified account and statement-currency checkpoint — 2026-10-28 UTC

Development runtime is `74d559cead93ca6073cd469697a1a5e5b31221e6` through [#1000](https://github.com/Fullworth-prod/FullWorth/pull/1000), following [#999](https://github.com/Fullworth-prod/FullWorth/pull/999) at `c556f22ffd51782202b6a3cf9c4ca6fed83977f8`. Both passed their own final-head gates, exact source/tested/integrated tree comparisons and source readback; both branches remain. This documentation revision still requires its own protected checks; it does not predeclare an own merge SHA.

**Completed and verified:** account-security response/token/redirect contracts; truthful already-verified versus email-sent handling; fixed EN/ES uncertainty guidance without application write replay; server session preservation on unexpected success; valid-byte-preserving JSON export checks. Statements preserve recognized explicit currency evidence, withhold conflicting/invalid/unknown units and reject ordinary-word/vertical-separator suffix mistakes. No conversion or historical bulk retagging. Recognition uses bounded installed framework metadata; the legacy no-declaration USD-format fallback remains a documented limitation.

Final #1000 source `10fac283688b9e215a75cc4992956692edd4f109` passed all10 checks:3,062 .NET/368 Node, zero failed/skipped/backend/offline build warnings/errors,53 new parser cases plus6 actual PDF-to-test-database cases and six PostgreSQL scopes. Browser/native stages were conditional for that API-only change. #999 source814153ae passed all5 checks,3,003 .NET/368 Node, fresh Android compilation,8 setup+41 account HTTP cases per pinned engine, full themed/EN/ES/recovery/virtual-key/HTTP/parser/disposable encrypted restore checks. These are CI/build/synthetic results, not provider/physical-device/real delivery/current-release real recovery/legal acceptance.

**Implemented, awaiting external acceptance:** #972 fresh owner Wells Fargo visibility/initial sync; #912 controlled provider lifecycle; #762 private expected-bill/import truth and any older non-USD statement's original-unit review; #970 real subscription/access/renewal/billing-party evidence; #293 real payroll; #251/#258 physical Android/iPhone; #291/#669 same-release two-owner/document/security/deletion/delivery, nonempty real statement/database/both-keyring clean-host/bootstrap/retention and qualified legal proof. Prior authorized read-only clean-runner recovery remains actual partial evidence, not wholly missing or current-release acceptance.

**Deferred:** #245 deletion/cleanup activation is unauthorized; MAUI retirement requires parity/support decision; Financial Home expansion waits for MV-01–MV-06 value/economics. Creator features stay default-off/terms proposed; all three selected light/dark pairs remain implemented.

See [the detailed milestone audit](deploy/MILESTONE-CLEANUP-AUDIT-20261027.md), [account evidence](deploy/ACCOUNT-SECURITY-RESPONSE-BOUNDARIES-20261028.md) and [currency evidence](deploy/STATEMENT-CURRENCY-EVIDENCE-20261028.md). Preserve the full milestones0–8 goal and continue independent reproducible-bug/source review; this batch does not finish the goal or all #934.

Master/last separately recorded deployment remain `9540b2616841e9794d8f8c07616edcd1e339982c`; no fresh host inspection or deployment occurred. No spending/activation, new credentials/grants/settings/secrets, outreach/payouts, real private exports, destructive actions, other-thread messages or hourly automation. Development integration is not deployment. Earlier checkpoints below are retained history; fresh Git refs govern.

---

# Newest verified statement-precision integration — 2026-10-28 UTC

Verified runtime baseline is `2a72b8912e73a157a797c3ceddf6e51694f9d0e6` via [#997](https://github.com/Fullworth-prod/FullWorth/pull/997), following #996. Exact sourced83c678fdb69caa71ea3e35dc1368ddf0ae94437 passed all10 checks; source/tested2f72bcc91915581b1eb087b53f214492e5b9466f/integrated treecbe1c90ecaff4f6e5855bf6538fc0b6fc754139e matched. Five source blobs read back exactly; branch retained.

**Completed and verified:** raw evidence-backed AI candidates1.005/0.005/-0.005 previously passed conversion as1.01/0.01/-0.01 and were marked ready. All four candidate monetary fields and signed line items now enforce the existing two-decimal storage policy before mapping. Converter rounding is removed; accepted values remain exact. Existing narrower AI bounds, zeros/trailing zeros/credits, currency/evidence/completeness guards are retained. The former three-decimal happy fixture is now supported two-decimal evidence, with17 explicit rejection/four preservation cases. No new currency/schema feature or AI activation/inference.

Actual final CI40646521357:2,966 .NET/229 Node, zero failed/skipped/backend/offline warnings/errors. PostgreSQL bank26(+12 focused .NET), Hosted Link durable53, consumed-token recovery12, monitoring124, bill confirmation118 and subscription17(+51 focused .NET) passed. Providers are synthetic and data isolated. Container PDF/OCR/cgroup/HTTP/secret-boundary/disposable encrypted database/file restore passed. Native and browser builds were conditionally skipped for this backend-only change; no fresh physical/provider/private-document/recovery/legal acceptance inferred.

#996 sourceb04cabce / integrated7b780855 previously verified the shared legal footer and six handoff updates:16 EN/ES normal/enlarged legal-navigation states,2,945 .NET/229 Node and full browser/security/disposable recovery. Its21-case report independently repeated the slow390px shift0 after #995; field performance/SLA acceptance remains distinct. The earlier verified headers below retain those exact source/artifact limits.

**Remaining:** audit other authorized journeys against real evidence. Real owner/provider/Wells Fargo/payroll/private expected-bill/statement accuracy, destination receipt, physical installed devices, same-release real recovery/two-owner/security and qualified legal gates remain open on existing issues. Prior authorized read-only clean-runner recovery is actual partial evidence, not wholly absent or current-release acceptance. MAUI retirement/support, Financial Home expansion and branch cleanup activation stay deferred for their recorded prerequisites. All three theme pairs remain selected; creator features default-off/terms proposed.

Master/last separately recorded deployment remains9540b2616841e9794d8f8c07616edcd1e339982c. No deployment/promotion, spending/paid activation, new credentials/grants/secrets/settings, merchant contact, private export, branch deletion, other-thread messages or hourly automation. Goal is active; these verified slices do not complete all milestones. This follow-up only records existing evidence; its own protected PR must pass before integration. Earlier dated material below is preserved history; fresh Git refs govern.

---

# Verified runtime prerequisite and shared-footer follow-up — 2026-10-28 UTC

Verified prerequisite is `4ac115e232a6c912d4c0165b839e69d8e955615e` via [#995](https://github.com/Fullworth-prod/FullWorth/pull/995), after #994 at43388bfc and documentation #993. Exact #995 sourcebe50d1bbf9ca87dce8845d93871e55c36afba3e8 passed all12 checks:2,945 .NET/229 Node, zero failed/skipped/backend/offline build warnings/errors. Source/testedee2a499/integrated tree85a8babf06a32b2f233a31cf8684840bd9cf4a7f matched. Fresh MAUI Android, APK/emulator installation+launch, iOS simulator and unsigned iPhone IPA builds passed; these do not establish physical/signed-device acceptance. Branches retained.

**Completed and verified:** #994 contracted204 passkey confirmation, validated options/CSRF/no redirects/no write replay, read-only ambiguity recovery and secure password/authenticator removal without WebAuthn; five EN/ES recovery surfaces/35 additional Spanish entries;320px Settings headings preserving2× text size/whole words. Its five checks ran2,941 .NET/229 Node. Both engines passed2,392/2,422 assertions and354 geometry/108 financial-state/12 menu cases each;12 recovery pages and disposable virtual-key enrollment/login/removal passed. #995 preserves an unknown zero-baseline percentage without losing supported dollar/currency/complete-month explanation.

**Bounded performance evidence:** #994 repeated the earlier0.216613 slow390px shift and captured loading width362→366/y221→229. #995 moved one shell stylesheet from interactive layout to persistent head; its21-case report recorded0 shift in that slow sample, no observer drops/duplicate stylesheet links. This is laboratory startup stability, not a field/speed/SLA or physical-device pass. Public/auth routes now request the scoped asset; no overall transfer reduction is claimed.

**This revision:** nonhome legal footer links lacked homepage spacing/target styles. Shared wrapping rules give44px targets/20px gaps, bounded labels and keyboard access. Content/destinations remain unchanged. Isolated actual CSS: eight original failures/eight corrected passes across EN/ES320/390 and100/200% text. The real browser suite now covers16 legal-navigation states. Its final-head protected PR supplies this revision's integration evidence; no own merge SHA or physical/legal acceptance is predeclared.

**External acceptance:** #972 fresh owner Wells Fargo/initial sync; #912 controlled provider/error/device lifecycle; #762 private expected-bill/import truth; #970 merchant/subscription/billing-party evidence; #293 real posted payroll; #251/#258 physical Android/iPhone; #291/#669 same-release two-owner/document/deletion/delivery/security, nonempty real statement/database/both-keyring clean-host/bootstrap/retention and qualified legal proof. Prior authorized read-only clean-runner recovery remains actual partial evidence, not wholly missing or current-release acceptance.

**Deferred:** #245 branch deletion/cleanup activation is outside authority; MAUI retirement needs parity/support decision; Financial Home expansion waits for MV-01–MV-06 retained value/economics. Creator features default-off, terms proposed. All three light/dark pairs remain selected.

See [audit](deploy/MILESTONE-CLEANUP-AUDIT-20261027.md), [budget](deploy/PWA-PERFORMANCE-BUDGET-20261027.md), [actual laboratory evidence](deploy/PWA-PERFORMANCE-LAB-20261027.md) and [footer scope](deploy/RECOVERY-FOOTER-NAVIGATION-20261028.md). Preserve the full goal. Verify this revision's final checks/handoff, then audit remaining authorized source work; do not declare all milestones/goal complete from these slices.

Master/last separately recorded deployment remain9540b2616841e9794d8f8c07616edcd1e339982c. No deployment/master promotion, spending/activation, new credentials/grants/secrets/account changes, merchant contact, private export, branch deletion, other-thread messages or hourly automation. Development integration is not deployment. Earlier checkpoints are retained history; fresh Git refs govern.

---

# Verified milestone cleanup and pending security batch — 2026-10-27 UTC

PR [#983](https://github.com/Fullworth-prod/FullWorth/pull/983) squash-merged into development as `11dc0b3d3babded2ac717018b76be30f5c20fcbd`. Exact source `97617ab3046d960a6f8c30b9c2f53f5d36b10c90` passed all 17 checks; tested merge candidate and integrated tree both equal `8029ce5a8fcad14f10ec1892d5085dec73bee1e1`. Main CI 40462649383 executed 2,892 .NET and 127 Node tests with zero failures/skips/backend build warnings. PostgreSQL, Chromium/WebKit, Android emulator and actual iOS simulator install/launch passed. These are CI/simulator results, not private provider, physical device, delivery, recovery or legal acceptance.

Completed and verified: shared complete-month comparison guards; nullable unsupported/mixed-currency stream analysis; source-account ambiguity rejection that preserves existing bill evidence; bounded read-only simulator lookup recovery and early failure evidence. #984/#985 were closed as superseded, not individually merged; #932's unique historical prepend was preserved verbatim in [the milestone audit](deploy/MILESTONE-CLEANUP-AUDIT-20261027.md) before accurate supersession. All branches remain.

Pending integration: existing #979 is being used for .NET 10.0.14 package/runtime and SDK 10.0.403 security maintenance plus the independent #986 statement-category alert correction and #987 trusted-origin reset-email correction. Focused #986 source `bbfafef25eca3dbdececfc98a6cb24be86d9f5e5` passed 2,879 .NET/127 Node; #987 source `8441272b22db10a4ecff42ea3ceadae02e76375e` passed 2,881 .NET/127 Node, zero failures/skips/backend warnings. Their combined dependency head must pass current protected and applicable relational/browser/native checks before integration. Do not claim combined success from focused results. #988 is a separate tests-first currency-ambiguity retention investigation; do not duplicate or call it fixed yet.

Implemented, awaiting external acceptance: #972 fresh owner-initiated Wells Fargo connection/visibility; #912 controlled provider/error/device lifecycle; #762 private expected-obligation/import comparison; #970 actual subscription/billing-party evidence; #293 real payroll; #251/#258 physical Android/iPhone installed flows; #291/#669 the outstanding real nonempty statement/database/both-keyring clean-host/bootstrap/retention, same-release two-owner and qualified legal evidence. Exact minimum prerequisites and prior recovery distinctions are in the milestone audit. Synthetic fixtures do not close these issues. No new grants/private exports/account changes or real delivery are authorized.

Deferred with concrete reason: branch deletion/cleanup activation (#245) is outside the non-destructive scope; new merchant connectors require documented capability/consent; creator activation and unapproved milestone expansion remain default-off/proposed. Continue independent reproducible bug evaluation while checks run; preserve the complete active cleanup objective.

Development integration is not deployment. No production/master promotion, host mutation, spending, paid activation, credential/grant/secret/account change, outreach, destructive operation, private financial export, other-thread message or hourly automation occurred in this cleanup pass. Existing production records below are historical evidence, not a fresh host inspection.

---

# Verified merchant/UI software checkpoint — 2026-10-26 America/Denver

PR [#978](https://github.com/Fullworth-prod/FullWorth/pull/978) squash-merged into development as `ccec80e44c8c2c8be451b2d176ed25c8e983fa91` after all five exact-head checks passed on `d6a828510b69ad9f06e77933dd783a8bee060cd1`. Tested candidate `c3576d286d388430546169d62c459404bd524acc`, final source and integrated tree all equal `b6352dc1d182b9286b9e78ea138fe48e2c94638b`. Branch preserved; active ruleset24230011, strict four required checks, zero required approvals, resolved threads/no bypass verified. No review threads/submissions outstanding.

All three owner-selected families are now implemented as browser-local styles across public Home and signed-in Overview: Editorial serif/open comparison; Workspace cobalt rail/list-detail; Story ivory/charcoal/copper payment→comparison→evidence. Each has light/dark mode, EN/ES, native keyboard controls and safe blocked-storage fallback. Home sample selection/disclosure and account-aware entry work. Existing financial calculations, original currencies, ownership and coverage/timing qualifiers remain. A single payment does not establish renewal; fictional annualized examples stay conditional. Reduced-motion/performance profiles remain respected.

Actual final-source [CI40423941923](https://github.com/Fullworth-prod/FullWorth/actions/runs/40423941923):2,870 .NET +127 Node, zero failed/skipped; backend/offline builds zero warnings/errors; Android compiled. Chromium2,188/WebKit2,212 theme assertions,330 geometry cases per engine **including108 financial-state and12 menu cases**; zero layout/contrast/unexpected errors. Existing responsive672/native-select126/ARIA37/subscription54 per engine and account/security/planning/navigation recovery passed. Separate [confirmation40423941922](https://github.com/Fullworth-prod/FullWorth/actions/runs/40423941922) passed38dialog/74BFF/24Hosted cases; dependency40423941939 passed. Both-engine real disposable preference/admin checks precede bounded GET-only auxiliary fixtures; no production rate-limit/CSP change.24 WebKit screenshot CSP denials matched exact observed tool empty-rule injection. Disposable encrypted recovery fixtures are not real production clean-host acceptance.

Final artifact12699324836 SHA256`c15dedad88ccb6def1d9c212c08aba1a0e40792847a7e88b13d197ca5e9ab863` downloaded and verified. Both final auditJSON files are clear. Six desktop and six phone Home frames are pixel-identical to visually accepted c66e534 captures (artifact12678346695 SHA256`8bee057556e1a00532840526b860262c2e82715ff4ae80fa6e9c135d6fa35d75`). All six matched1487×1058 anonymous full boards, focused typography/layout/color/assets/copy, six Overview frames, six English phone views and enlarged menus were actually inspected. Root `design-qa.md`:passed; only P3 optical font/marker refinement remains, not another required design loop. Same-origin licensed Inter and generated fictional EN/ES statement art have provenance in the runbook.

Owner-private [verified phone/desktop previews](https://drive.google.com/drive/folders/1AXHz6QJBtwVZ6wwakpqhaLXAS3JjoNNk) contain12 actual public example images; list/permission readback verified. The existing [design document](https://docs.google.com/document/d/1saHL9hvcqRpG1NQvAQ0Xe5hywWPfM7BuMS5Gmo8iWUA) retains its gallery and records implementation/preview links. No sharing broadening or private customer export.

Merchant software remains integrated through #971/#977: independent access/renewal/arrangement/dates/amount/currency, source/age/conflict evidence, single-payment review, EN/ES, owner-scoped immutable/idempotent revision-safe writes and export/erasure. Direct merchant verification remains Unavailable; no supported authorized consumer-wide connector was established. Document confirmation uses existing exact-owned linked-bill statements, not a standalone receipt/cancellation upload system or a live merchant check. #970 remains open for real acceptance; #972 remains real fresh Wells Fargo visibility acceptance. Do not close either using fixtures.

**Next checkpoint:** owner review of these implemented previews, then separately authorized release promotion/deployment and actual provider/device/private-financial/recovery/legal acceptance. This completes the authorized merchant/UI software integration, not all #934 or release readiness. Inspect current dependency PRs#979/#980/#981 separately; no upgrade outcome is claimed here. Old handoff#932 remains separate and must not overwrite this newer record. Master remains`9540b2616841e9794d8f8c07616edcd1e339982c`; no production host inspection/deployment occurred. No paid activation/spending/grants/account/secret changes, merchant contact, payouts, branch deletion or hourly automation. Earlier pending-selection/UI and billing-lock checkpoints below are historical.

---

# Current roadmap checkpoint — 2026-10-26

PR #971 merged into development as `7c01abf61034b10d0288ee8efe1eb61361b9d913` after all 18 checks passed on exact source `a0e48340f2fd3b781a457282d7ad61e055e72d37`. Tested merge-candidate `a0e577225a57d064c8a32d52d24d4c3e631e1d0d` and integrated tree both equal `2d011031eab6edea96431b80c8db3f50fe9bdb4e`.

Completed software: owner-private subscription evidence review with independent renewal/access, honest unavailable merchant integration, dated per-field evidence, EN/ES, safe BFF/recovery, privacy ownership, relational/browser coverage. CI 40280400491 passed 2,870 .NET +106 Node and all 18 checks; browser 54 subscription cases per engine. See current context/runbook for exact evidence and limits. #970 remains open for real acceptance; do not close private/device/provider/recovery/legal gates using fixtures.

**Next authorized product work:** implement **all three existing design pairs as selectable themes**, each with light/dark, across public Home and signed-in Overview. The human selection is now explicit; old “pick1/2/3” blockers are obsolete. Reuse existing FullWorth mark/icons, resolve all six exact reference images, plan tokens/layout/accessibility/persistence, implement in the existing repository through connected tools, verify responsive EN/ES/financial-state/motion/keyboard behavior and visual fidelity, then integrate only after protected final-head checks. No production promotion/deployment authorization accompanies this choice.

No deployment occurred; master/live remains9540b2616841e9794d8f8c07616edcd1e339982c. Hourly automation stays off; source branches preserved.

---

## Bank-link hotfix deployed and independently verified — 2026-10-25 America/Denver

The owner explicitly approved this guarded deployment. Verified live release and master are
`9540b2616841e9794d8f8c07616edcd1e339982c`; integrated release tree
`4a60de3eac68f891887ee017af4b2100ea94649d`. Production checkout is clean and its
Git HEAD, release marker, environment release ID and running API/Web identities agree.

[#975](https://github.com/Fullworth-prod/FullWorth/pull/975) promoted only #973's bank-link
cancellation fix, tests and handoff after14 final-source checks passed on6764e155.
Exact-master CI40257284360, all four CodeQL languages40257284548 and governance40257284186 passed.
Image artifact12623132717 is nonexpired,365,661,542 bytes, SHA256
`32595d2e0dd8d942a64ebbe2e81e36efb9a3b33d1564df7dfbc3c8c76fae16b7`.
Guarded deployment40257893875 actually verified image/SBOM attestations, took fresh encrypted
backup snapshot63c7835ac56597724bbccdee77a096ed4c4ab98ebc47fccaf1b103dbfbd94037
before runtime replacement, and passed host/beta/public readiness. Postdeployment auth40258169056
passed both non-destructive bearer-token and browser-cookie/logout boundaries.

Independent SSH verification passed permissions, release integrity, exposure, runtime and API/Web
readiness. Private before/after verification found all36 existing tracked environment fields unchanged
(excluding intended release ID), all five core financial-table counts unchanged, and the same
latest migration20261025020500_AddPlaidLinkCompletionAttempts. No merchant-verification schema was
deployed. Private evidence: /home/debian/fullworth-recovery-evidence/predeployment-integrity-bank972-20261025.json
and postdeployment-integrity-bank972-20261025.json. Counts do not prove private expected-bill truth.

Fresh-host recovery40257392831 succeeded with runner/tools9540b261, restoring the protected
pre-hotfix source release3fd3aa5 snapshot8067b8e455c187515a36ce7bec89002383021068874bf22144f5a5ced3bc24f6.
Read-only provider denials were verified; no private recovery artifacts were uploaded.
This is a current-tooling restore of the prior live release, not a claim of a restored9540 backup,
nonempty-real-statement acceptance or disaster-bootstrap acceptance.

**Real bank acceptance remains open:** #972's old consumed token stays fenced. The owner has been
told to start a fresh secure Wells Fargo connection and confirm bank visibility and initial sync.
Do not replay the old token, reset permits, remove accounts or manufacture a connected result.
The code fix's passing fixtures and deployment do not prove the owner's actual bank is connected.

**Active goal continues:** complete merchant subscription verification #970/#971 and the newly
requested full UI overhaul of BOTH the public homepage and signed-in Overview. The owner explicitly
selected both surfaces and requested a clean, professional system, planned then implemented after
this deployment. Treat that as the latest design brief; earlier colorful concepts were not selected.
Audit current screens, document the concrete design, implement and verify responsive/accessibility/
reduced-motion/performance states while preserving financial behavior. Do not deploy these new
features or redesign without separate authorization.

Preserve #971 at its actual GitHub head; initial source65ade1d is NOT integrated.
Its17 PostgreSQL checks passed; its filter quoting and three explicit security inventories/coverage
registrations still need correction. Additional UI/evidence refinements are conversation scratch,
not committed or tested. Read current source/failures before resuming, and merge this release
ancestry into that branch rather than duplicating work.

Hourly automation stays off. Paid/creator activation, new credentials/account grants, secret changes,
spending/outreach/payouts and private financial exports remain unauthorized. Existing temporary
read-only recovery access retains its original expiry and scope. Broader provider/device/legal/
nonempty-statement/two-owner/disaster-bootstrap gates stay open.

- The master release branch at candidate `9540b2616841e9794d8f8c07616edcd1e339982c` is the verified deployed release.
Currently verified live production release: `9540b2616841e9794d8f8c07616edcd1e339982c`.

---

## Authorized bank-link hotfix release — 2026-10-25 UTC

The owner explicitly approved deploying the tested bank-link fix in this chat. This supersedes
the earlier pending-authorization note below. Promotion and deployment must still pass current
protected checks, exact-master signed-image verification, fresh backup and guarded production
health/authentication checks. Approval does not authorize real-bank token replay, automatic relink,
paid activation, new credentials, secret changes or unrelated feature deployment.

Scope: #973's bounded finalization after browser disconnect, its tests/runbook and verified handoff.
The only application runtime change from the currently live release is the Hosted Link completion
cancellation boundary. #971 merchant-subscription features and the requested homepage overhaul are
excluded; continue those after this deployment. The owner requested a clean, professional homepage
revamp, planned then implemented, with its precise public/Overview scope being clarified.

The old interrupted Link attempt remains fenced. After verified deployment the owner must initiate
a fresh secure Wells Fargo flow and verify bank visibility and initial sync. Keep #972 open until
that actual provider acceptance is observed; fixture success alone is insufficient.

- The master release branch at candidate `3fd3aa5e019d35f11418c526aeaca3d772bd37ea` is the verified pre-promotion master.
Currently verified live production release: `3fd3aa5e019d35f11418c526aeaca3d772bd37ea`.

---

## Bank-link browser-disconnect fix verified in development — 2026-10-25 UTC

Development runtime: `6f0b27a624da4c4e56d92493b8c1646907585950`.
Master and verified live production remain `3fd3aa5e019d35f11418c526aeaca3d772bd37ea`; no new deployment occurred.

The owner reported Wells Fargo showed success in Plaid but was absent from FullWorth.
Read-only host evidence found an interrupted initial Hosted Link finalization with no saved bank;
token exchange succeeded, item lookup began and browser Account.DisposeAsync disconnect events
immediately followed. No private financial values, tokens or session IDs were published.

[#973](https://github.com/Fullworth-prod/FullWorth/pull/973) fixes the reproduced cancellation path.
Before the durable one-time exchange fence, browser cancellation is honored. The fence, single
exchange, item lookup and atomic persistence then run under a separate four-minute server deadline,
awaited by the handler. Ownership, consent/session expiry, nonce/concurrency and no-reexchange guards
remain. Real provider/database failures, independent timeout and process termination remain fail-closed.

All four new disconnect cases failed on old source `9685da0c10f70ed7c3c7d5b8a25c2d3e5cb57643`
in PostgreSQL run40246135156 (16 prior scenarios passed). Corrected source
`796e1c0dbeedf707cb044fb4b30b48aef50906ae` passed all nine checks before merge.
Tested candidate and integrated tree: `68a848b9f1a9f05f8cab800089f0a8b16b0d819f`.
Main40246345177 passed2,792 .NET/106 Node, zero failed/skipped; Android/container/dependency passed.
Hosted40246345197 passed22 actual PostgreSQL recovery and53 durable-replay tests plus12 actual
network/relational fault scenarios; bank-lifecycle/monitoring/confirmation suites passed.
These use synthetic providers and do not establish real Wells Fargo acceptance.

**Next required release decision:** the current merchant goal explicitly reserves master promotion/
production deployment for separate authorization. Obtain that authorization before guarded release.
Do not reset the interrupted permit, replay its consumed token, delete an existing account or initiate
a real relink automatically. After authorized deployment, the owner must start a fresh secure Link
session and verify bank visibility and initial sync. Keep [#972](https://github.com/Fullworth-prod/FullWorth/issues/972)
open for that live acceptance. Detailed source/release handoff: deploy/BANK-LINK-BROWSER-DISCONNECT-972.md.

The original merchant-subscription goal/#970 remains active. Preserve separate open #971 at initial
head65ade1d: its17 new PostgreSQL checks passed, but the workflow's test filter needs shell quoting
and three explicit security endpoint/resource-coverage inventories need registration. Initial main CI
passed2,826 tests and failed those three inventory/coverage guards; no #971 integration is established.
Additional source refinements were prepared in conversation scratch only, not committed. Read actual
GitHub source and failures before resuming; do not duplicate the PR or treat scratch as tested source.

Hourly automation remains off. No production, real-bank, credential/account-setting, paid/creator,
outreach/payout or destructive action occurred. Existing UI concept selection and broader external
provider/device/legal/recovery gates remain unchanged.

---

## Completed guarded deployment and current-release recovery — 2026-10-25 UTC

- The `master` release branch at candidate `3fd3aa5e019d35f11418c526aeaca3d772bd37ea` is also the verified deployed release.
Currently verified live production release: `3fd3aa5e019d35f11418c526aeaca3d772bd37ea`.

Normal guarded deployment is verified complete; this is not a claim that every external-beta acceptance gate is complete. No paid feature/creator activation, payout, outreach, branch deletion or hourly-automation restart occurred. Earlier deployment/billing/recovery failures below are dated history, superseded by this verified checkpoint.

- [x] #965 application release plus #967 guarded configuration-probe correction and #968 reproducible Windows SDK pin integrated through protected PRs. Exact-master CI/signing40225561325 passed; deployment40226147172 and same-release authentication40226442461 passed.
- [x] Actual live Git/marker/environment/running revisions verified; expected migration applied; all36 tracked existing configuration fields and five core financial-table counts unchanged. Production readiness, owner/roles, disabled subscription enforcement and operational timers passed.
- [x] New deployed-release encrypted snapshot `8067b8e455c187515a36ce7bec89002383021068874bf22144f5a5ced3bc24f6` protected and verified:405 objects/8,045,790 bytes, production overwrite/delete denied by provider policy. Independent fresh-runner recovery40227647810 passed with source=runner=live release and actual read-only-provider denials. Context contains exact artifact/hash/private evidence pointers.
- [x] Owner-held Windows-profile-encrypted recovery kit created and round-trip verified; temporary S3 credential excluded. Actual disaster bootstrap remains unexercised.
- [ ] Complete the still-separate nonempty-real-statement, two-owner/document/security/legal, controlled Plaid/network/private expected-truth and physical-device acceptance. Do not close #912/#762/#293/#251/#258/#291/#669 from synthetic fixtures or broaden the actual restore claim.
- [ ] Continue #934 only with reproduced, independently actionable source defects. Three Overview concepts remain unselected; retain reduced-motion/performance/financial behavior and wait for a human selection before visual redesign.

This development reconciliation retains the deployed master safeguards; no new application runtime changes are introduced. Preserve source branches and older #932. Hourly automation remains off; creator/paid activations stay off.

---

## Independent recovery proven; Windows toolchain checkpoint — 2026-10-25 UTC

- The `master` release branch at candidate `1041bde352c2d30b01719c6d492c6ae284cd1bf1` awaits corrected exact-master CI.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

Independent production recovery [40223645645](https://github.com/Fullworth-prod/FullWorth/actions/runs/40223645645) actually passed on a fresh GitHub-hosted runner using the approved read-only credential and provider-protected snapshot `46772e80141cfd2528cf3c17b885bb651fa1b20749b0d0e05db1d6218d2c90da`. Its private metadata pins runner release `1041bde352c2d30b01719c6d492c6ae284cd1bf1`, backed-up live release `dd31836703bd110a30f303ed3ce9fd13c0f61d82`, explicit provider read-only denials and completion at 2026-10-25T18:57:26Z. No recovery artifacts were uploaded. Nonempty real-statement acceptance remains explicitly unestablished.

#967's guarded configuration-probe fix passed all nine source checks and merged as `1041bde352c2d30b01719c6d492c6ae284cd1bf1`. Its subsequent master CI 40223585134 hit an independent Windows toolchain failure: the floating Microsoft aka.ms download selected SDK10.0.403/runtime10.0.14 and redirected to a blob endpoint returning HTTP409. Official .NET10 release metadata still identifies SDK10.0.402/runtime10.0.13 (release date 2026-10-13); these are also the versions used by the passing source checks. The correction pins only the two Windows main-CI SDK inputs to 10.0.402. No build/test/branch gate is weakened, no alternate untrusted feed is added, and no application runtime is changed. Require new final-head/master checks and exact-release signing before deployment.

An owner-held recovery kit was encrypted with Windows DPAPI CurrentUser and round-trip verified off the production host. It contains repository/password/snapshot metadata, excludes the expiring S3 key and requires the current owner Windows profile. Disaster bootstrap from that kit is a separate, unexercised operator procedure. The temporary read-only key copy remains owner/SYSTEM-only because automatic review rejected its deletion; its provider access expires after 24 hours.

Production remains on the healthy existing release. No deployment or paid activation has occurred. Preserve the real-provider/device/legal/nonempty-statement distinctions, branches and disabled hourly automation. Private completion record: `/home/deploy/fullworth-acceptance/recovery-results/run-40223645645.json`.

---

## Independent recovery configuration probe — 2026-10-25 UTC

- The `master` release branch at candidate `e9e5687d7affb4525e1159efceb514cad69ce0dc` awaits corrected real recovery acceptance.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

The owner approved the temporary 24-hour, single-bucket Object Read only key. Actual S3 reads passed; synthetic write/delete returned HTTP403/AccessDenied. The recovery-only bundle is privately staged, with no production write credential transferred.

Fresh GitHub-hosted recovery run [40222367338](https://github.com/Fullworth-prod/FullWorth/actions/runs/40222367338) failed before acceptance. A real Restic probe against the protected snapshot reproduced a lock-write rejection on ordinary `cat config`; `--no-lock cat config` and the exact frozen snapshot list succeeded. The correction routes only the verifier's initial configuration probe through its existing guarded recovery wrapper. Normal verification/capture/maintenance keep locks. The regression executes the real verification entry point: it fails on the old source and passes on the corrected source.

The independent recovery gate remains open until the corrected exact-master workflow passes. Require protected final-head checks, current-master signed image/SBOM material, real recovery proof, guarded deployment and same-release health/authentication verification. No production update has occurred; paid activations stay off. Preserve prior evidence and source branches. A temporary local read-only credential copy remains restricted to its owner and SYSTEM because automatic approval review rejected deletion; the key expires after 24 hours.

---

## Release promotion complete; independent recovery remains gated — 2026-10-25 UTC

- The `master` release branch at candidate `e9e5687d7affb4525e1159efceb514cad69ce0dc` is separate from deployment.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

[#965](https://github.com/Fullworth-prod/FullWorth/pull/965) promoted the reviewed development release plus independent recovery safeguards through the protected PR process. Exact source `d636072a02cf21bfebff8a987d09a74876f74244`, tested and integrated tree `a9682dde73c4e63dcc536213b3cbd5f8d6bdc816`. All 17 final-source checks passed: 2,786 .NET/106 Node; 14 recovery-runner Python tests and full shell/secret boundaries; PostgreSQL bank 26+12 related xUnit, Hosted 53 durable/16 recovery+12 relational faults, monitoring 124, confirmation 118; Chromium/WebKit 672 geometry+126 native+37 ARIA per engine plus 38 dialog/74 BFF/24 recovery cases; Android and unsigned iPhone packaging. CodeQL passed all four languages, automatically closed both password-storage findings, and showed zero open PR findings and unresolved threads.

This is a release promotion, **not a deployment**. Exact-master CI/signing [40195520636](https://github.com/Fullworth-prod/FullWorth/actions/runs/40195520636) is running; governance 40195520603 passed. Require successful current-master image/SBOM attestations and real independent recovery before guarded deployment. The owner authorized preparation and deployment; hourly automation stays deleted/off.

Actual SSH inspection verified the existing production checkout and release marker at `dd31836703bd110a30f303ed3ce9fd13c0f61d82`. A fresh normal encrypted backup completed at 2026-10-25 12:15 UTC; all host/public readiness checks passed after services resumed. The completed snapshot `46772e80141cfd2528cf3c17b885bb651fa1b20749b0d0e05db1d6218d2c90da` was copied server-side into the separately enabled R2 `immutable-recovery/` bucket-lock prefix: 399 encrypted objects / 7,879,162 bytes, verified object-by-object. The valid production credential received HTTP409/ObjectLockedByBucketPolicy for synthetic overwrite and delete within that prefix. Live Restic capture/tagging/lock cleanup remain outside this prefix. Private metadata: `/home/debian/fullworth-recovery-evidence/protected-backup-46772e80141c.json`.

**Required approval remains:** the saved separate recovery credential fails with SignatureDoesNotMatch. A Cloudflare Object Read only key scoped only to `billwatch-production-backups-01`, expiring after 24 hours, is prepared but uncreated. Browser security requires action-time approval for new access. The pending request also specifies use on a fresh GitHub-hosted runner to restore the encrypted backup. Do not create the key or run dependent recovery before approval, copy production write credentials into the runner, or claim the clean-host gate passed.

Use the new manual exact-master production-environment recovery workflow after a valid separate read-only bundle is privately staged. It proves explicit 403/AccessDenied write/delete failures against an unlocked synthetic canary, verifies the exact frozen snapshot through the existing database/statement/both-keyring verifier, and retains metadata only. Passwords pass in memory into mounted tmpfs secrets; the received bundle, read-only credential and private logs stay in a private per-run tmpfs directory. Frozen-copy no-lock mode is restore-only and refuses mutable/live repository paths. Detailed handoff: `deploy/INDEPENDENT-RECOVERY-20261025.md`.

The old zero-runtime inventory and R2 AccessDenied paragraphs below are historical evidence, superseded for current host state by the fresh inspection and protected-copy proof above. Independent production restore, nonempty real-statement recovery and same-release provider/physical-device/security/legal acceptance remain distinct and open. Paid features, creators and other activations remain default-off; no new UI concept was selected. Preserve branches and the fail-closed cleanup guard.

---

## Completed accessible interaction slice — 2026-10-25 UTC

Verified development runtime `1b1de0cd56aeb55ca66e0c8f04e44433d25366fd`; current release candidate on `master` `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3`; last independently recorded live production `dd31836703bd110a30f303ed3ce9fd13c0f61d82` remains separate.

- #963 fixes16 ARIA selection/expansion/busy bindings across Bills,Activity,Privacy,Transactions. Exact source `32769d3313f83ddcbe5058fa827ecf159d471d64`, source/merge tree `eb56c14a9460a55db7f2079bdf77734b1e08a378`. All five final-head checks passed:37 new state checks per engine,672 geometry+126 native cases per engine,2786 .NET/106 Node,38 dialog/74 BFF/24 recovery browser cases; container security/disposable recovery and Android passed. Context records exact runs/artifact/readback.
- Three runtime checkpoints #960/#961/#963 complete for this owner-authorized pass; prior context/roadmap history preserved. No failing check or unpublished source remains. Hourly automation stays off; stop with verification headroom.
- Broader #934/R6 remains open: physical VoiceOver/safe areas, further consolidation and human choice among three Overview concepts are not complete. #912/#762/#293/#251/#258/#291/#669 external gates stay open. No production/master promotion or activation.
- Next independent source inspection: keyboard focus restoration/live-region feedback after failed Activity/transaction refresh with synthetic held responses; reproduce before fixing and preserve financial data/no write replay.

---

## Completed measured responsiveness and native recovery slices — 2026-10-25 UTC

Verified development runtime: `938a2a09ca812396dfd00b1ae96130ed3fb4553d`. Current release candidate on `master`: `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3`. Last independently recorded live production release remains `dd31836703bd110a30f303ed3ce9fd13c0f61d82`; no deployment or host acceptance in this pass.

- **#934 R1/R6 measured overflow slice completed via #960**, merge `b21e2eb77492a1a67fb4dcc6fbd7738db59c5738`, exact source `c9bb0b15a5e7d3c425681f808f0504b6560def2a`.672 geometry+126 native cases per engine at320/375/390/430/768/1024/1440, EN/ES, light/dark,100/200% text, reduced motion and held loading passed. Actual2765 .NET/106 Node plus38 dialog/74 BFF/24 recovery browser cases passed. No global masking/font reduction. Artifact12590827471 checksum/reports/screenshots verified; context has full evidence.
- **Native recovery and ownership prevention completed via #961**, exact source `7487c2b3cd799a64b966f89c38ddfc89fd297adf`, merge `938a2a09ca812396dfd00b1ae96130ed3fb4553d`. Reject false success for missing/inactive/wrong-session evidence, pace status requests within a fresh provider budget, use monotonic deadline and preserve cancellation/explicit fresh sessions. Expand ownership scanner coverage for completion attempts/generic accesses/renamed contexts.
- Final #961 all eight checks passed:2786 .NET including21 native cases,106 Node,18 negative guard fixtures; PostgreSQL53 durable/16 consumed-token/12 relational faults; Android,unsigned iPhone,container security/disposable recovery. Source/integrated tree `1fcb654e27796a3f42f5f4be47051b1dff5b2b37`. Main40172730461/Hosted40172730377/dependency40172730392/iOS40172730437. Fixture and build evidence is separate from real provider/device/recovery acceptance.
- **Keep broad R1/R6/R4 acceptance open.** Physical safe areas, VoiceOver/device QA, further visual-system consolidation and owner choice among three Overview concepts remain. No new visual redesign was chosen. #912/#762/#293/#251/#258/#291/#669 external evidence remains open; no public/private acceptance is inferred from fixtures.
- Hourly automation stays off; source branches retained. Older #932 remains a separate historical handoff PR after fresh diff inspection. Next bounded source work: audit remaining dynamic ARIA/busy states and meaningful interaction regressions; no production promotion, paid activation, secret/rule/account changes, outreach/payouts or private exports.

---

## Completed #912 software recovery milestone — 2026-10-25 UTC

- Verified development runtime: `1d6c114d9d62f9619b0903b95449b98829c12963`.
- The `master` release branch at candidate `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3` remains separate from deployment.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

[PR #958](https://github.com/Fullworth-prod/FullWorth/pull/958) implements the #912 **software recovery milestone**: owner/session-bound durable permits; protected Link-token clearing before one-time exchange; conditional final bank/session/permit persistence; committed-result reconciliation without re-exchange; interrupted/stale fail-closed recovery; and explicit bank review before a fresh Link session. It adds an owner-bound table and additive migration, with no production migration performed.

Verified final source: `a2c6a2f094197e6d583fbe0f097cbfa41d4c5aec`; final source and tested merge-candidate tree: `bdb284cb68f22d66620f480c00a8b80549d19da0`. Development runtime integration: `1d6c114d9d62f9619b0903b95449b98829c12963`.

[Main CI](https://github.com/Fullworth-prod/FullWorth/actions/runs/40164677190) passed **2,765 .NET and 106 Node tests**, zero failed/skipped, and matched the committed EF model/migration. Backend and offline builds have zero warnings/errors. All 12 exact-source check runs passed, including Android, unsigned iPhone package, dependency and production-container checks. Android and unsigned iPhone builds have zero warnings/errors. [PostgreSQL Hosted recovery](https://github.com/Fullworth-prod/FullWorth/actions/runs/40164677162) passed **16 consumed-token cases, 53 durable-replay cases and 12 relational fault scenarios**: six TCP acknowledgements lost after real server ReadyForQuery; two server-trigger rollbacks; two after-prepare stale-writer atomic rollbacks; composite-owner FK/cascade and owned deletion preserving foreign state. Provider responses are synthetic.

Other exact-source PostgreSQL suites passed **26 bank-lifecycle race checks plus 12 related xUnit cases**, **124 monitoring** and **118 bill-confirmation** cases. [Chromium/WebKit](https://github.com/Fullworth-prod/FullWorth/actions/runs/40164677191) passed **24 Hosted Link recovery, 38 dialog and 74 BFF boundary cases**. Tests verify no false connected state, no silent exchange/new-session retry, localized bank-review links and explicit fresh session creation. Native guidance directs bank refresh first. No installed-device acceptance is inferred.

Runbook: [Hosted Link recovery boundaries](deploy/HOSTED-LINK-RECOVERY-20261025.md). A later separately authorized release must verify migration/backup/lock safeguards and prevent mixed old/new completion writers from bypassing the durable permit. Never remove/reset an Exchanging or Interrupted permit just to retry the consumed token.

**#912 stays open** for controlled Plaid Sandbox/error-mode and physical-device acceptance. The software milestone does not satisfy real provider/device/production recovery, qualified legal, #934/vNext as a whole, or other release gates. #762/#293 private expected-bill/import/payroll/provider proof, #251/#258 physical devices, and #291/#669 real clean-host/off-host/both-keyring/security/legal proof remain open without fabricated evidence. Source-level fixture results must not be promoted into those claims.

The `master` release candidate remains `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3`; latest independently recorded live release remains `dd31836703bd110a30f303ed3ce9fd13c0f61d82`. This pass merged development only. No master promotion, deployment, production migration, paid activation, financial/secret/account change, payout, outreach or private-data export occurred. Branches are preserved; do not enable the old-name cleanup guard.

The three new Overview design concepts still await human selection; this is functional recovery UX, not selection or implementation of a visual redesign. Preserve reduced motion/performance profiles and financial behavior. Creator terms stay proposed and features default-off. Current canonical repository is `Fullworth-prod/FullWorth` (ID `1344061157`).

This verified checkpoint supersedes candidate/pending notes below; prior history is preserved.

Next: preserve #912's remaining real-provider/device acceptance and obtain the highest-priority missing release evidence. Continue independent useful source work from fresh state without duplicating #958. Do not close broader gates from this software milestone.

---

## Completed development reliability checkpoint — 2026-10-25 UTC

- Verified code integration: `0a3ec424086a02bc81c85044660da8011e1b7879` through [#953](https://github.com/Fullworth-prod/FullWorth/pull/953).
- The `master` release branch at candidate `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3` is separate from the recorded deployment.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

The scoped bank synchronization, monitoring composition and manual-confirmation defects (#940/#951/#954), plus BFF false-success/token recovery and existing vNext R4/R5 connection/onboarding changes, are implemented and integrated after final combined verification. This does **not** mark all of MV-01, vNext #934, release readiness, real-provider/device/recovery/legal acceptance or the creator program complete.

[Integration #953](https://github.com/Fullworth-prod/FullWorth/pull/953) merged into development as `0a3ec424086a02bc81c85044660da8011e1b7879` after **all nine** checks passed on exact final source `c3f58dacf2852aaf4e6e698c0060c316f56c019f`. The tested merge-candidate tree and integrated tree both equal `3020e22b57bd1ebc7039775307df54967a4ced9a`.

[Final main CI](https://github.com/Fullworth-prod/FullWorth/actions/runs/40150705166) executed **2,749 .NET and 104 Node tests**, zero failed/skipped and zero backend/offline/Android build warnings/errors. Android, container, HTTP security, passkey/browser and disposable encrypted-backup/recovery fixtures passed. Dedicated PostgreSQL suites passed **26 bank-lifecycle**, **53 Hosted Link**, **124 monitoring** and **118 bill-confirmation** cases. [Chromium/WebKit](https://github.com/Fullworth-prod/FullWorth/actions/runs/40150705140) passed **38 dialog plus 74 BFF scenarios**. These repeated/isolated suites are not a claim of real-provider, installed-device or production recovery acceptance.

Final-head visual artifact `12581863951` was downloaded and SHA256 verified as `92bd74ec419c235d623eeeef91eb3e4a3c147ecfdb749f4ed605777b602de763`; four screenshots were inspected for 320px first-sync/Activity, 390px Account and Spanish Activity states. This is the existing vNext integration, not implementation of the three unselected new mockups.

Current release state: master advanced independently through #878; that is repository state, not evidence of deployment. The latest independently recorded live proof remains the October 21 guarded deployment/authentication smoke. This pass merged development only and dispatched no production deployment or master promotion.

Code issues #940/#951/#954 are closed as completed in development. Represented PRs #941/#942/#943/#944/#945/#948/#950/#952/#955/#956 were closed as **superseded, not individually merged**; all ten source branches were verified present. No branch was deleted.

Continue #912 failed/unknown-commit consumed-token and controlled provider recovery; #762/#293 private expected-bill/import/payroll/provider evidence; #251/#258 physical Android/iPhone acceptance; and #291/#669 immutable off-host/real clean-host statements plus both-keyring recovery, controlled two-owner/document/security and qualified legal acceptance. Those gates remain open. No paid/creator/passkey/AI activation, financial account/secret change, outreach, payout or private financial-data export occurred.

The three new Overview visual concepts still require human selection; preserve financial behavior, reduced-motion and performance settings. Creator terms remain proposals and features default-off. Use the current canonical repository `Fullworth-prod/FullWorth` (unchanged repository ID `1344061157`); do not enable its old-name branch-cleanup guard without separate authorization.

Next engineering work must start from fresh development/source/check state and the remaining open priorities, not duplicate the represented source PRs. Earlier roadmap snapshots are historical.

---

## Release branch identity reconciled — 2026-10-25 UTC

- The `master` release branch at candidate `33223f74d171e0af2fc39b5a1c94ee2ceaaae7c3` has advanced; deployment of this newer commit is not established here.
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

The `master` branch advanced independently through [release PR #878](https://github.com/Fullworth-prod/FullWorth/pull/878) on 2026-10-25. This records repository state, not a deployment or new launch approval. The latest independently recorded live evidence remains the October 21 [guarded deployment](https://github.com/Fullworth-prod/FullWorth/actions/runs/39665707749) and [same-release authentication smoke](https://github.com/Fullworth-prod/FullWorth/actions/runs/39666163983). No fresh host inspection or later deployment is established by this reconciliation.

The reliability work remains in development integration [#953](https://github.com/Fullworth-prod/FullWorth/pull/953), pending its final-head checks. Keep real recovery, two-owner/provider/statement, physical-device and qualified legal gates open. Do not promote/deploy or activate billing/creators/passkeys/AI merely to reconcile these documents. Earlier release identities below are historical.

---

## Verified production release — 2026-10-21 UTC

- The `master` release branch at candidate `dd31836703bd110a30f303ed3ce9fd13c0f61d82` is independently verified deployed by [guarded deployment #39665707749](https://github.com/Fullworth/FullWorth/actions/runs/39665707749).
Currently verified live production release: `dd31836703bd110a30f303ed3ce9fd13c0f61d82`.

[Same-release authenticated smoke #39666163983](https://github.com/Fullworth/FullWorth/actions/runs/39666163983) passed. Remaining launch blockers: real protected off-host/clean-host statement and both key-ring recovery, controlled two-user/provider/document acceptance, physical device testing and qualified legal review. Deployed PR #801 (via release PR #804) provides opt-in Face ID/passkey first-step login but does **not** enable passkeys in production or change account MFA.

---

## Active execution priorities — market research update, 2026-10-18

This update changes planning, not production configuration or launch approval. The near-term job is **trustworthy, evidence-backed recurring-bill change monitoring**, initially validating internet/mobile bills for US household bill payers. This customer/category focus is a hypothesis to test, not proven demand or exclusive differentiation.

**Do next, in order:**

1. Correct financial coverage, comparison, and unavailable/zero states; reuse existing open work rather than duplicate it.
2. Complete the remaining same-release security, recovery, provider, device, statement, and legal acceptance.
3. Validate the problem with consented interviews and known-truth bill cases.
4. Prove costs and the complete payment lifecycle, then offer a small controlled paid pilot.
5. Observe repeat value, paid renewal, and contribution before scaling one acquisition channel.

See [the execution queue](#22-market-validated-execution-queue), [current state](#4-current-development-snapshot), [sequencing rules](#5-roadmap-sequencing-rules), [measurement definitions](#27-product-metrics-roadmap), and [the critical path](#30-critical-path-from-today). Historical release notes below do not override the current snapshot or the open acceptance gates. No item is marked complete merely because this plan was written.

---

## Release evidence reconciled — 2026-10-18 UTC

- The `master` release branch at candidate `422718fad7d05a3729b08d461929d0d60c6761a6` matches the last verified guarded deployment.
Currently verified live production release: `422718fad7d05a3729b08d461929d0d60c6761a6`.

[Guarded deployment #25](https://github.com/Fullworth/FullWorth/actions/runs/39053793950) and [same-release authentication smoke](https://github.com/Fullworth/FullWorth/actions/runs/39054021470) both completed successfully for this exact SHA. This is the last verified deployment record, not a new host inspection. Issue #291 still has three open security evidence gates: provider-enforced immutable/off-host recovery protection, separate clean/compromised-host real-data restore including statements and both key rings, and complete exact-release controlled security acceptance. A one-user smoke or CI fixture restore does not close them.

Current development base is `db4248d78b6ec0ccec290e7ebd6b0b49bfac466d`. PR #773 (password-once verification) and PR #774 (transaction evidence/resilience) are unmerged development work, not live changes. Passkeys remain disabled pending Apple association and physical-device acceptance; no payment/AI/security controls are enabled by this checkpoint.

## Earlier checkpoints (historical; current release identities below are superseded)

## Verified release checkpoint — 2026-10-16 UTC

- The `master` release branch at candidate `8c64cc8f7cdf519a6214be47c2016f601331150e` is verified live.

Currently verified live production release: `8c64cc8f7cdf519a6214be47c2016f601331150e`.

[Guarded deploy #24](https://github.com/Fullworth/FullWorth/actions/runs/38932402673) succeeded for the exact release after [master CI](https://github.com/Fullworth/FullWorth/actions/runs/38930703375), CodeQL and governance passed. Deployment verified image provenance/SBOM attestations, runtime identity, server production/beta checks, and public API/Web readiness. Read-only host verification matched both checkout and verified release marker to this SHA; public modal CSS, JavaScript and BFF assets matched approved Git blob hashes. No bank was disconnected during verification.

This release includes the hybrid website styling and themed bank-disconnect modal only; development-only passkeys remain disabled and unpromoted. The Bills empty-state follow-up is development work, not claimed live. Installed-iPhone acceptance and the remaining provider/recovery/legal gates are separate.

## Earlier checkpoints (historical; superseded for current release identity)

## Release checkpoint — 2026-10-15 UTC

- The `master` release branch at candidate `b275ad413a0532cdd2c42ee6ab3f9a1a4ed3fdd2` has not been verified as deployed; the last verified live release is `457e7e4b77a88714e8870e369a1aaf17e76e2de2`.

Currently verified live production release: `457e7e4b77a88714e8870e369a1aaf17e76e2de2`.

- On October 15, the verified Web/PWA hybrid redesign was promoted to `master` at `b275ad413a0532cdd2c42ee6ab3f9a1a4ed3fdd2`; [exact-master CI](https://github.com/Fullworth/FullWorth/actions/runs/38696477773) passed. No guarded production deployment of this newer SHA is established. A later operator check reported SSH port 22 unreachable on the VPS; resolve host console/SSH access and reverify runtime before any further guarded deployment. Preserve last verified deployed release identity separately from repository state.

- [Guarded production deploy #23](https://github.com/Fullworth/FullWorth/actions/runs/38690114274) succeeded on 2026-10-15 at 06:05 UTC. Pinned SSH, exact-release provenance/SBOM attestations, image identity, database-role separation/migrations, native OCR and kernel containment, file-backed secrets/non-disclosure, permissions, runtime/exposure, and public API/Web readiness passed. The host's verified release marker matches `457e7e4b77a88714e8870e369a1aaf17e76e2de2`.
- [Production Auth Smoke](https://github.com/Fullworth/FullWorth/actions/runs/38690396582) passed on the same release: API login/refresh, protected read endpoints, non-admin denial, export secret/storage boundaries, Web cookie login, authenticated app/BFF, antiforgery issuance, and logout invalidation. Mutation probes were disabled; this does not prove two-user ownership or statement/provider acceptance.
- [Exact-master CI #1797](https://github.com/Fullworth/FullWorth/actions/runs/38681858810), [Governance #36](https://github.com/Fullworth/FullWorth/actions/runs/38681858771), and all three exact-master CodeQL analyses passed. Attested production image artifact `11948796248` expires 2026-10-22 04:32 UTC. PR #748 fixed the OCR cgroup observer race without relaxing limits; PR #749 promoted it.
- Direct post-deployment verification confirmed release identity, public HTTPS readiness, private exposure boundaries, the Owner role, disabled subscription enforcement, active backup/readiness timers, configured alerting, and append-only backup-client policy. Snapshot availability is verified; a new post-deployment snapshot, separate clean-host recovery, provider immutability, and external alert delivery are not established by these checks.
- Keep payments/subscription enforcement and AI-derived persistence disabled. Broader launch remains gated by controlled statement and two-user ownership acceptance, Plaid lifecycle/payroll acceptance, physical-device checks, actual reboot recovery, clean-host recovery with real statements and both key rings, provider-enforced immutability, external alert delivery, and qualified legal/license review.
- Next: collect those remaining acceptance results against this deployed release. Preserve production data and the existing manual guarded deployment path; do not redeploy merely to publish handoff documentation.

## Previous handoff snapshots (historical; superseded by checkpoint above)

# FullWorth Product & Engineering Roadmap

## Owner-approved release policy — 2026-10-14

On 2026-10-14 the owner explicitly approved removing the independent-review requirement to release as a solo maintainer. The approved policy permits zero required approvals while retaining mandatory pull requests, strict current-branch checks for `Backend build and tests`, `MAUI Android build`, `Linux production container`, and `Dependency review` (GitHub Actions app 15368), thread resolution, deletion/force-push restrictions, and an empty bypass list. Read back the saved ruleset before merging; authorization is not evidence that GitHub saved it. Independent review is no longer a release prerequisite under this decision. Host identity, real recovery, attested exact-master artifacts, and deployed acceptance remain required.

This decision supersedes earlier independent-approval requirements below. It does not mark production as deployed or waive data-recovery gates. Physical-device acceptance follows verified deployment.

Last updated: 2026-10-18

Status: Active planning document

Completion notation: `~~strikethrough~~` means the roadmap item is completed to the level of evidence the item requires. Unstruck items remain open, partial, or awaiting real-environment acceptance.

Repository: `Fullworth/FullWorth`

Integration branch: `development`

Release branch: `master`

Primary product direction: **PWA-first**

Near-term product promise: **Know when your bills change — and why.**

Long-term aspiration, not current coverage: **Your entire financial life. One app.**

Strategic category: **Financial change intelligence**

Core bill-intelligence promise: **Know when your bills change — and why.**

Commercial objective: build toward a durable multi-million-dollar recurring-revenue business by earning trust, retention, and paid monitoring value rather than by maximizing feature count.

Durable product strategy: `FULLWORTH_PRODUCT_STRATEGY.md`

---

## 1. Purpose of this roadmap

This document is the durable, detailed development roadmap for FullWorth.

It is intentionally broader than a short TODO list. It defines:

- what FullWorth is trying to become;
- the order in which major product and engineering milestones should be completed;
- the security and data-integrity rules that must remain true while the product evolves;
- the concrete deliverables expected in each milestone;
- the tests and acceptance evidence required before a milestone is considered complete;
- the difference between repository-complete work and real-environment acceptance;
- the gates that must be satisfied before MAUI retirement, private beta, revenue activation, broader public release, and later scale work;
- which product ideas are committed near-term work versus later product-direction candidates.

This roadmap must not be treated as implementation truth when it disagrees with current source code, current exact-head CI, or verified production state.

### Authority order

When sources disagree, use this order:

1. Current source code.
2. Exact-head CI results for the branch/commit being considered.
3. Verified production evidence.
4. `FULLWORTH_CONTEXT.md` while that legacy filename remains required by continuation tooling.
5. This roadmap.
6. Older planning notes, issue text, stale PR descriptions, and historical chat summaries.

The roadmap should be updated when major milestones are completed, when product direction changes, or when a new technical constraint materially changes sequencing.

---

# 2. Product north star

FullWorth's committed near-term focus is trustworthy recurring-bill change monitoring: what changed, what the available evidence supports, and what to check next. Broader financial-life coverage is a long-term option to earn through customer evidence, not the initial acquisition promise. Internet/mobile household bill review is the first validation focus; no demand or pricing result is assumed.

The long-term customer experience should answer, with as little manual work as possible:

- What changed in my financial life?
- Why did it change?
- How much does it cost me now?
- What will it cost me over time?
- What recurring commitments do I have?
- Which accounts or providers need my attention?
- What important financial events happened recently?
- What should I know before the next charge, renewal, due date, or account problem?
- Where did the supporting evidence come from?
- How confident is FullWorth in the explanation?

The product should feel like premium consumer fintech, not enterprise administration software.

## 2.1 Strategic category and commercial wedge

FullWorth's category is **financial change intelligence**.

The product should continuously:

1. detect meaningful financial changes;
2. explain why they happened;
3. quantify current and longer-term impact;
4. prioritize what deserves attention;
5. show the evidence supporting the conclusion.

Recurring bills remain the initial wedge because FullWorth can combine posted transaction facts, statement/provider evidence, deterministic comparison, and validated explanations into a concrete customer promise.

Expansion into planning, cash-flow context, subscriptions, liabilities, net worth, and other financial domains should strengthen this monitoring relationship rather than turn FullWorth into a generic feature-parity dashboard.

Competitive rule:

- do not chase every feature offered by all-in-one finance products;
- compete on earlier detection, stronger evidence, clearer explanation, lower false-alert rates, less manual work, and better trust;
- require a new module to improve trust, time to value, retention, monetization, acquisition efficiency, or operational leverage before treating it as strategic work.

The compounding product moat should come from:

- normalized recurring financial history;
- provider-specific bill/statement understanding;
- evidence-linked change history;
- deterministic financial validation;
- user-specific corrections and outcomes;
- high-quality evaluation and security regression coverage;
- reliable alerting, ingestion, recovery, and provenance.

The scale path is:

trustworthy monitoring
→ retained users
→ paid recurring value
→ repeatable acquisition
→ scalable recurring revenue.

Detailed positioning, monetization, growth, moat, and business-stage guidance lives in `FULLWORTH_PRODUCT_STRATEGY.md`.

## 2.2 Market-validated execution queue

Research review: 2026-10-18. FullWorth must earn its differentiation: basic increase alerts already exist in [Capital One Eno](https://www.capitalone.com/digital/tools/eno/spending-insights/), and [BillInsight](https://billinsight.ca/pricing) already offers bill explanations. Public offers establish competition, not their accuracy or our customers' willingness to pay. Avoid asserting that AI explanation or subscription tracking alone is a moat.

The following queue takes precedence over speculative expansion. IDs are durable planning references, not GitHub issue numbers. Every unchecked item remains unfinished. Owners below are roles, not newly assigned GitHub users. Target counts and durations are proposed pilot steering criteria, not population estimates, benchmarks, or promised launch dates.

| ID / priority | Work and owner | Dependencies | Acceptance evidence |
| --- | --- | --- | --- |
| MV-01 / P0 | Financial truth and mobile first value — engineering | Existing bill/ledger/activity/connection work; #762; controlled fixtures | Posted outflow, recognized bill total, and cadence-normalized estimates are distinct. Currency/period/exclusions and account/date coverage are visible. Zero, unknown, missing history, stale and failed reads are distinct; no unsupported all-clear. Corrections survive sync; phone safe areas and fallback assets work. |
| MV-02 / P0 | Same-release trust acceptance — engineering + operator; qualified reviewer for legal | Exact candidate and evidence bundle; #291, #669, #251, #258, applicable #293 | Remaining recovery/security gates plus controlled two-user, provider, statement, deletion, alert-receipt, and relevant installed-device proof; qualified Terms/Privacy/license review. Preserve the approved solo-maintainer governance policy. |
| MV-03 / P1 | Problem and first-value validation — founder + consented reviewers | Interview consent; secure handling before documents | Initial target: 20 opt-in problem interviews and 10 consented known-truth bill comparisons, with recruitment/exclusions, error cases, and disagreements recorded privately. Seek at least 5 recent matching problems and 3 concrete pilot commitments as directional signals; revise the offer if absent. |
| MV-04 / P1 | Actual cost and supplier lifecycle — founder + engineering | Authorized contracts/invoices and provider lifecycle review | Reconcile costs for paid, trial, dormant and errored connections; test disconnect separately from archive/delete. Record payment, infrastructure, usage and support costs. Actual costs replace scenario assumptions; no free connected tier or lifetime commitment is approved by this roadmap. |
| MV-05 / P1 | Controlled paid pilot — founder + engineering | MV-01/02/03/04 and REVENUE_READINESS.md gates | Initial aim: 5–10 independent paying pilot customers, not staff/test/free accounts; complete signed-webhook/entitlement/cancellation/refund/failure proof, clear offer/support, reviewed terms and controlled cohort rollout. The owner-selected launch prices of USD 9.99/month and USD 99.99/year remain unverified live offers; no billing enablement is implied. |
| MV-06 / P1 | Repeat value and retained contribution — founder + engineering | Mature MV-05 cohorts and authoritative payments/costs | Observe second monthly payment opportunities, 30/60/90-day contribution as cohorts mature, reasons for loss, quiet-month usefulness, and support burden. Include pre-renewal cancellations in the denominator; annual activity is not annual renewal. |
| MV-07 / P2 | One repeatable acquisition channel — founder | Reliable first value, positive measured contribution, acceptable retention/support, approved cash budget | Test a bounded opt-in community/content/educator channel; measure qualified activation, independent paid conversion, retained contribution and fully loaded acquisition cost. No scraping, mass DMs, paid-positive reviews or spending authorization implied. |

MV-03 interviews and MV-04 cost discovery may run alongside engineering; their customer-document or paid-product portions remain gated. No outreach, access to private billing records, production changes, spending or new supplier contracts are automatically authorized by a planning item.

### MV-01 financial acceptance cases

Use synthetic fixtures in Git and separately consented private real-world cases. Cover promotion expiry, one-time credit, usage/service changes, annual renewal, partial/catch-up payments, refunds, descriptor drift, pending-to-posted corrections, missing history and no-change/ambiguous evidence. Review amount, currency, period, source references, explanation support and unexplained residual. Ten cases are an initial learning set, not a claim of representative accuracy.

A payment-amount change is not necessarily a rate increase. A one-time credit is not recurring savings. Annualized impact requires a supported period and explicit assumptions. No-data or no-history must not turn into a reassuring green state. A known unresolved critical money or unsupported-cause defect blocks the affected release/paid workflow until fixed and retested.

### Intended pricing and unresolved cost evidence

Owner-selected intended launch offer, updated 2026-12-20: **USD 9.99/month or USD 99.99/year**, with a seven-day card-required free trial for eligible new accounts. This supersedes the earlier 2026-10-24 offer and prior price/trial experiments. The exact sandbox prices were verified; this does not prove configured live Stripe Prices, production availability or authorization to charge. Validate billing currency, exact Price IDs, interval and displayed totals before activation. Disclose actual renewal, refund and trial terms, verify reminder/cancellation delivery, and preserve all launch gates. The annual offer is USD 19.89 (approximately 16.59%) below twelve monthly payments before applicable tax; upfront cash is not immediate profit.

[Plaid billing documentation](https://plaid.com/docs/account/billing/) describes subscriptions that can remain billable for errored or unused Items; [Item removal](https://plaid.com/docs/api/items/) has a separate lifecycle. Hiding a connection is not cost/access termination. Verify the actual contract and products.

Measure actual payment/Billing fees, provider usage, trial/dormant-connection costs, support and infrastructure before concluding that the intended offer is viable. Earlier fee/variable-cost scenarios are not current contracts or measured costs. See [Payments](https://stripe.com/pricing) and [Billing](https://stripe.com/billing/pricing); actual agreements control. Keep annual cash and service-period revenue separate, and do not stack App Store and web fees on the same sale.

### Plaid production onboarding and cost controls — planned (November 1, 2026)

The owner-supplied Plaid **Pay As You Go** submission screen displayed the following product prices. These are **onboarding-screen estimates, not an executed contract, approved production access, invoice or permission to incur charges**. Reconcile product eligibility, pricing units, taxes/minimums/discounts and any future changes against the final Plaid pricing schedule before enabling production billing. An Item generally refers to a financial-institution connection; confirm the actual billing unit and product usage for our integration rather than assuming every linked account or transaction is independently billed.

| Draft-selected product | Screenshot rate (USD) | FullWorth activation policy to validate |
| --- | --- | --- |
| Transactions | $0.30 / Item / month | Primary posted-transaction and bill-recognition feed; request only where needed and consented. |
| Recurring Transactions | $0.15 / Item / month | Supporting recurring-payment signal; retain deterministic validation rather than treating predictions as truth. |
| Balance | $0.10 / call | Use only for intentional freshness requirements; cache appropriately and never poll per page view. |
| Liabilities | $0.20 / Item / month | Optional obligations feature, not the default requirement for first bill-change value. |
| Investments — Holdings | $0.18 / Item / month | Optional portfolio feature; gate per eligible, consented Item. |
| Investments — Transactions | $0.35 / Item / month | Optional portfolio history; do not activate merely because Investments was selected. |
| Investments Refresh | $0.12 / successful call | **Draft selection needs review**: defer unless a justified, measured on-demand use case exists. |
| Transactions Refresh | $0.12 / successful call | Bounded explicit recovery/manual freshness use; do not refresh automatically on navigation. |

**Execution and release gates (MV-04 supplier-cost work; unchecked until verified):**

- [ ] **Verify onboarding and contracts:** confirm the exact selected products, provider approvals, final executed Pay As You Go rates, billing account, authorization/consent, and production access. No signature, payment method, product activation or submission is established by the screenshot; none is authorized by this roadmap edit.
- [ ] **Inventory actual link-token and product requests in current source:** distinguish configured dashboard access from products requested at Link creation and later additions; map product, Item, user ownership, consent, purpose, and expected charge before changing any code. Keep Plaid credentials/tokens server-side.
- [ ] **Default to minimum necessary data:** prioritize Transactions and, when useful, Recurring Transactions for the recurring-bill promise; request Balance, Liabilities, and Investment features only for supported, consented workflows with measured user value. Do not fetch unneeded investment holdings or history for ordinary bill-monitoring Items.
- [ ] **Make refresh spend bounded:** server-side per-user/Item rate limits, cooldown and in-flight deduplication for chargeable calls; no automatic refresh on reload/navigation; stale-data and recoverable-error UI must not claim fresh data. Test retries, timeouts, reconnections, and concurrent requests without accidental extra chargeable operations.
- [ ] **Build a sanitized usage/cost ledger and monitoring:** account for recurring billable Items, active/trial/dormant/errored connections, product enrollments, Balance calls, successful refresh calls, provider invoice corrections, and support cost. Alert on cost spikes and agreed budget thresholds; do not log credentials, raw financial transactions, full account numbers, private statements, or tokens.
- [ ] **Test connection lifecycle and economics:** distinguish hiding, disconnecting, revoking and Plaid Item removal; verify provider billing termination and retention obligations from actual contract/invoices before presenting any cancellation as cost elimination. Avoid automatic destructive Item removal to control spend.
- [ ] **Gate paid pilot on evidence:** reconcile actual Plaid invoices to server-side usage and the intended subscriber prices, include unpaid and errored Items, and show measured per-activated-user and per-paying-customer contribution. Obtain explicit authorization before paid activation or new commitments; do not infer margin from screenshot rates.

This plan adds no product, credential, consent, spending, provider account mutation, production change, or completed test claim. Preserve the current release/security acceptance gates.

### Creator referral acquisition — planned after trust and revenue gates

Owner request, 2026-10-24: plan creator codes/links, attributed subscription collections, commission liabilities and monitoring. The [creator referral specification](CREATOR_REFERRAL_PROGRAM.md) defines the proposed rules, data boundaries, reporting and acceptance cases. Writing this plan does not implement the feature, enable billing, authorize outreach, select a payout provider or move funds.

| ID / sequence | Deliverable | Completion evidence |
| --- | --- | --- |
| CR-0 | Confirm intended pricing; record proposed terms, actual costs and launch decisions | Reviewed specification; no invented fee/cost assumptions or live configuration claim |
| CR-1 | Default-off creator/code administration and server-bound customer attribution | Deterministic code/link precedence, expiry, frozen attribution, owner isolation and audit-correction tests |
| CR-2 | Collected-payment allocations and immutable commission ledger | Durable financial uniqueness; real relational rollback; signed-event retry/order/refund/dispute and 12-month service-boundary tests |
| CR-3 | Founder dashboard and reviewed payout previews | Payment-to-ledger reconciliation; pending/available/reserved/paid balances; concurrency, stale-data and duplicate-payout negatives |
| CR-4 | Scoped creator view, disclosure/terms and operational acceptance | No customer bank/bill data; creator isolation, mobile/accessibility and non-live payout reconciliation evidence |
| CR-5 | Small approved pilot after MV/revenue gates | Exact-release lifecycle/legal/product acceptance, actual configured Prices and separate outreach/payment authorization |
| CR-6 | Evidence-based expansion | Mature retained contribution and funded obligations; no assumed conversion/annual-renewal result |

Proposed pilot: 20% of eligible collected subscription consideration after discounts, excluding tax/refunded/lost-dispute amounts; eligible service only within the first 12 calendar months, USD-only initial scope, 30-day referral window, minimum 30-day hold and USD 25 payout threshold. These are recommendations pending accepted terms. One annual service year may qualify; a late monthly-to-annual switch must prorate to the original earning-window end. No lifetime commission or automatic customer discount is included.

At the prior October planning prices, the proposed rate would leave USD 6.39 monthly and USD 47.99 annually before processor, refund and service costs. These historical examples are not current launch economics; revalidate creator terms and payout examples separately before activation. Record actual costs before interpreting those as margin or profit. Codes measure attribution; they do not establish incremental acquisition causally or recover every cross-device visit. CR work must not displace financial truth, #934, #291/#669 or other unresolved release-safety gates.

### Scope held back until evidence supports it

Do not expand budgeting/net-worth parity, money movement, automated negotiation, unlimited AI chat, international distribution, speculative advisor white-labeling, or broad paid acquisition while the queue's trust and economics gates remain open. Keep existing supported functions safe; this does not authorize deleting modules or retiring MAUI.

If users want a one-off explanation, test a bounded review offer rather than forcing recurring billing. If bank-link trust prevents activation, evaluate a secure statement-first route as an experiment, not a feature already shipped. A full research dossier is retained privately by the founder; only this execution summary and public supporting sources belong in this public roadmap.

### Experience principles

Prefer:

- immediate access to the most important financial change;
- large, readable amounts;
- clear monthly and annualized impact;
- concise explanation before detail;
- premium rounded surfaces;
- strong visual hierarchy;
- polished loading, empty, offline, and error states;
- mobile-first ergonomics;
- fast installed-PWA startup;
- accessible contrast and keyboard/touch behavior;
- dark/light theme support;
- evidence-backed explanations;
- truthful uncertainty.

Avoid:

- cluttered dashboards;
- admin-like forms as the main user experience;
- forcing users to manually categorize every transaction;
- presenting AI guesses as facts;
- hiding the evidence behind financial conclusions;
- fake controls or placeholder actions;
- financial arithmetic performed by AI when deterministic code can do it exactly;
- unnecessary duplication between Web/PWA and MAUI.

---

# 3. Non-negotiable technical and security rules

Every roadmap milestone inherits these rules.

## 3.1 Authentication and token isolation

- Plaid access tokens remain server-side and protected at rest.
- Web bearer and refresh tokens remain inside encrypted HttpOnly BFF state.
- Browser JavaScript must not intentionally receive bearer tokens, refresh tokens, Plaid access tokens, provider proof tokens, or external identity ID tokens.
- Protected client services must continue to obtain valid access through the existing authentication/token-refresh architecture rather than bypassing it.
- Authentication shortcuts must never be introduced merely to simplify development or testing.

## 3.2 Ownership isolation

Every user-owned database resource must remain ownership-scoped.

Preferred application check:

`UserId + resource ID`

For important database relationships, prefer ownership-enforcing composite relationships such as:

`(Id, UserId)`

Cross-user identifier manipulation should normally return 404 where appropriate rather than revealing that another user's object exists.

Staff/Admin/Owner roles must never imply permission to read another user's financial evidence.

## 3.3 Statement and document protection

- Physical statement paths must never be returned to clients.
- Uploads must continue to validate type, signature, size, and ownership.
- Raw statements and extracted text must not be logged.
- User-controlled paths must never be trusted.
- Storage changes must preserve deletion, quarantine, reconciliation, and recovery behavior.

## 3.4 PWA cache boundary

The service worker must not intentionally cache:

- authenticated HTML;
- BFF responses;
- API responses;
- transaction data;
- bill data;
- statements;
- tokens;
- cookies;
- account-specific content.

The safe baseline remains:

- generic public offline fallback may be cached;
- authenticated navigation remains network-first;
- financial data lives in server-backed application state, not browser offline caches.

## 3.5 AI boundary

AI may help with:

- candidate extraction;
- explanation drafting;
- evidence structuring;
- provider-document interpretation;
- ambiguity classification.

AI must not be the final authority for:

- ownership;
- money arithmetic;
- security decisions;
- persistence permission;
- historical comparison math;
- alert thresholds;
- factual evidence;
- access control.

A confident “we do not know yet” is preferable to an invented explanation.

The current AI direction is to evaluate existing, externally trained models through FullWorth's bounded server-side candidate-extraction contract. The first local evaluation candidate is Qwen3-4B Q4_K_M served by the pinned llama.cpp runtime. This is an evaluation choice, not production approval and not a claim of extraction quality. Existing deterministic code remains responsible for evidence validation, financial arithmetic, ownership, persistence, historical comparison, thresholds, and alerts. The earlier from-scratch model-training plan is superseded.

## 3.6 Production safety

Never:

- weaken HTTPS/proxy trust to pass a smoke test;
- bypass antiforgery;
- disable ownership checks;
- expose secrets in logs;
- deploy a feature branch directly to production;
- run destructive volume-removal commands against production;
- claim a security/recovery feature exists without proof;
- treat passing unit tests as proof of real provider behavior.

---

# 4. Current development snapshot

This section is the current release-readiness snapshot. It must be refreshed when a major security/release milestone lands, when the live production release changes, or when acceptance evidence materially changes.

## 4.1 Branch, release and acceptance position — reviewed 2026-10-18

- Development snapshot: `41e72e0a9dd2f61d2c1a8bcb1bc23c6fc52938cb` (#777 merged). Branch heads and checks must be re-read before implementation or release.
- Last verified live release recorded by [#291](https://github.com/Fullworth/FullWorth/issues/291): `422718fad7d05a3729b08d461929d0d60c6761a6`, supported by [deploy #25](https://github.com/Fullworth/FullWorth/actions/runs/39053793950) and [same-release authenticated smoke](https://github.com/Fullworth/FullWorth/actions/runs/39054021470). This planning update performs no new host inspection and establishes no newer deployment.
- Security program: **62/65, three gates open** according to the current #291 issue body. They are independently verified provider-enforced immutable/off-host protection; separate clean/compromised-host recovery of real statement files, database and both key rings; and complete controlled two-user/provider/statement security acceptance on the exact deployed release.
- Approved governance: zero required independent approvals under the owner's solo-maintainer decision, while mandatory PRs, strict required checks, thread/deletion/force-push restrictions and no bypass actors remain. Re-read actual saved rules before merging; do not reopen the resolved independent-review policy merely because old snapshots below require it.
- Recovery, provider/device, legal/commercial and payment acceptance remain separate from source implementation, green CI, a deployed endpoint, or an encrypted snapshot's presence.

### Work already in progress — do not duplicate

| Work | Snapshot status | Roadmap relationship |
| --- | --- | --- |
| [#773](https://github.com/Fullworth/FullWorth/pull/773), sign in once then choose secure verification | Open, targeting development | MV-01/02 authentication usability; no waiver of MFA or passkey verification |
| [#774](https://github.com/Fullworth/FullWorth/pull/774), transaction ledger trust | Open, targeting development | MV-01 outflow/currency/coverage and refresh behavior |
| [#775](https://github.com/Fullworth/FullWorth/pull/775), Activity reliability | Open, targeting development | MV-01 truthful alert scope and failed-read handling |
| [#776](https://github.com/Fullworth/FullWorth/pull/776), account trust and reversible archive | Open, targeting development | MV-01/04; archiving does not disconnect or delete financial history |
| [#777](https://github.com/Fullworth/FullWorth/pull/777), curated What's New | Merged into development | Implementation is not a production-promotion or installed-device claim |
| [#724](https://github.com/Fullworth/FullWorth/pull/724), saved guarded-deploy host | Open, targeting master | Separate operational proposal; not approved or executed by this roadmap update |

Existing discovery/financial-evidence changes #767–#770 are already represented in development. [#762](https://github.com/Fullworth/FullWorth/issues/762) records that Bills review/diagnostics, currency-safe totals and the no-eligible-history guard are deployed, while private expected-payment/rejection verification, cadence and ambiguity work remain open. Review that evidence before choosing new bill work; the narrower acquisition hypothesis does not defer existing customer correctness failures. The remaining likely independent MV-01 slice is Overview's recognized-total/coverage/no-history/zero-state clarity, subject to fresh code inspection and existing-PR checks.

## 4.2 Acceptance still required

Use [RELEASE_CANDIDATE.md](RELEASE_CANDIDATE.md), [#669](https://github.com/Fullworth/FullWorth/issues/669), [#291](https://github.com/Fullworth/FullWorth/issues/291) and [REVENUE_READINESS.md](REVENUE_READINESS.md) for actual evidence; do not fabricate completion here.

- Exact-release two-controlled-user ownership and authorized mutation proof.
- Plaid connect/update/reconnect, human return, provider failure and controlled revoke; applicable payroll acceptance in #293.
- Representative digital/scanned PDF/JPG/PNG statements, known-truth extraction, matching, comparison and explanations.
- Disposable account deletion and independent intended-destination alert receipt.
- Provider-enforced immutable/off-host protection and separate real-data clean-host recovery with both key rings.
- Applicable controlled reboot/runtime verification and installed-device acceptance (#251 Android; #258 iOS).
- Qualified review of the actual Terms/Privacy/commercial licenses and working support/billing routes.
- Actual costs, configured payment offer, signed webhook/entitlement/cancellation/failure proof and reviewed cohort rollout before routine charging.

The roadmap does not change subscription or AI persistence flags. Preserve deterministic financial authority and existing guarded deployment boundaries.

<details>
<summary>Historical 2026-10-14 and earlier development snapshots — superseded, not current instructions</summary>

## 4.1 Branch and release position

Current state as of 2026-10-14: see the authoritative continuation checkpoint in `FULLWORTH_CONTEXT.md` for repository work and recovery evidence. The operator reports no running production server. The recorded candidate artifact expiry has elapsed. The reported snapshot `726a1e85` restore had zero statement uploads and does not prove statement-file recovery or a separate clean-host exercise. PR #724's dispatch behavior is not approved by this documentation change.

Latest verified repository milestone: integration #739 and cleanup #740 are merged. FullWorth CI #1775/#1778 and Dependency Security #865/#868 passed; Android internal #78 and iOS internal #72 passed on the integration head. Cleanup passed all 1,348 backend tests with zero build warnings/errors. Governance verifier correction #741 also merged after exact-head FullWorth CI #1779 and Dependency Security #869 passed. Administrator settings remain incomplete; the verifier correction is not policy enforcement.

Use [RELEASE_CANDIDATE.md](RELEASE_CANDIDATE.md) as the release gate matrix and financial acceptance checklist. Governance configuration is now verified: one required approval, strict current-branch policy, four required GitHub Actions job contexts and no bypass actors. Independent review remains required; a prepared promotion is not launch approval. The verifier-detail correction in this change must pass exact-head CI and live workflow verification.

Historical repository snapshot as of 2026-10-06:

- The `master` release branch at candidate `c8858a38b38d7eb0888d273b9a1a409308e565b4` was promoted by PR #711; it is not a deployed release.
- Exact PR #711 checks passed on development head `0168093384961e4d2e9838c495fbaf5bfb2c279a`: FullWorth CI #1707, Dependency Security #798, and PR workflow #59. After promotion, master FullWorth CI #1708, Repository Governance #20, and CodeQL via Push on master #60 passed. The attested artifact is `fullworth-production-image-artifacts-c8858a38b38d7eb0888d273b9a1a409308e565b4` (ID `11435103773`, digest `sha256:39d566b68cdbef5dfd52ef616ce23642b8aa33e77fe26026f4f1c2ea135db823`; expires 2026-10-13).
- Current `development` head is `0168093384961e4d2e9838c495fbaf5bfb2c279a`, the squash merge for PR #710 and exact head promoted by PR #711. FullWorth CI #1707 and Dependency Security #798 passed on this head. PR #707's recovery passfile fix and PR #709's host-confirmation gate are included; none establishes remote R2 access or recovery. No deployment occurred.
- Guarded production deploy run #15 for the candidate failed closed before candidate startup. Its partial API/Web/edge report conflicts with follow-up read-only inventory of the OVH target: OVH 40.160.137.55 read-only inventory found zero Docker containers, zero Docker volumes, and a missing release marker; this conflicts with run #15's partial-runtime report.
- Remote R2 recovery returned AccessDenied with the host's configured backup credential; a separate read-only recovery credential is required. PR #708 fixes the verifier secret wiring but does not grant R2 access. Do not broaden the production backup credential or put secret values in chat, source control, command history, or logs.
- The copied backup tree on the OVH host has object-level parity only. It is not an off-host copy, verified encrypted Restic repository, or successful clean-host recovery.
- The candidate is not deployed. The historically verified release was `7e8571a26447538db249c862ad009487cce119bc`; it is not current live evidence. Do not start the public stack against an empty database: the OVH inspection found no Docker volumes and no release marker.
- Before deployment, reconcile which SSH target the guarded workflow addresses, install the separate read-only recovery credential through the approved secret-handling path, and complete isolated encrypted-repository integrity and restore checks. Keep the conflicting host observations unresolved until verified against the actual workflow target.
- Issue #291 remains 61/65, with four real-evidence/governance gates: provider-enforced immutable/off-host storage, compromised-host clean restore, independent-review policy, and exact deployed-release evidence.
### Release-readiness estimate

The earlier master candidate has historical repository/CI evidence, but its attested artifact has expired and guarded deployment failed before candidate startup. The updated development milestone still needs a verified promotion and a fresh exact-master artifact. Production deployment and same-release acceptance are incomplete. Public-release readiness remains blocked by the live host state and the remaining provider, recovery, device, legal, and governance evidence—not by the candidate's CI status.

### Security hardening program — issue #291

Issue #291 currently records **61 completed checks and 4 open checks**.

Major completed areas include:

- server-side BFF session/token isolation;
- bounded refresh-token families, logout/account-wide revocation, and security-stamp invalidation;
- strong reauthentication for destructive/security-sensitive operations;
- OIDC state/nonce/PKCE/correlation-cookie invariants;
- response-enumeration hardening;
- ownership and module-boundary ratchets;
- route-level and model-wide negative cross-user ownership coverage;
- model-wide same-user composite foreign-key enforcement for `UserId`-scoped relationships;
- endpoint inventory and cost-aware rate limits;
- body/header/request-line/content-type boundaries;
- Fetch Metadata / Origin CSRF defense in depth;
- CSP nonce/static-style hardening;
- statement download/export cache and disposition boundaries;
- parser/OCR pre-admission bounds;
- parser-worker TLS, authentication, replay resistance, and request integrity;
- per-document and per-image cgroup CPU/memory/PID containment;
- malicious/corrupt PDF/PNG/JPEG regression corpus;
- Data Protection key permission/rotation/recovery hardening;
- least-scoped file-backed production secret injection and live secret non-disclosure verification;
- future non-local PostgreSQL certificate-verified TLS requirements;
- dedicated least-privilege `fullworth_runtime` PostgreSQL role and one-shot migration/runtime credential separation;
- SSH/operator hardening and host/kernel/container patch-cadence verifier/runbook;
- immutable/pinned Actions and container-image references;
- signed build provenance and release SBOMs;
- bounded security-event logging, aggregation, and incident-response runbooks;
- encrypted backup/restore verification and restored-asset permission checks.

The four remaining #291 items are now evidence/governance gates rather than ordinary feature-code work:

- complete immutable/off-host storage proof before relying on backups for destructive incidents;
- exercise compromised-host recovery, not only ordinary failure recovery;
- finish the branch-governance decision for independent approving reviews where GitHub permissions allow;
- make no production-security claim without direct evidence from the exact deployed release.

Repository ruleset `FullWorth protected branches` is active for both `master` and `development`, requires pull requests, blocks deletion/non-fast-forward updates, requires review-thread resolution, has no bypass actors, and reports this connection cannot bypass it. Its current required approving review count is **0**, so the branch-governance checklist item remains open until that policy decision is deliberately completed through an admin-capable GitHub path.

### Document parser and OCR containment

The repository implementation now has hard OS-enforced document-processing containment:

- isolated parser worker;
- authenticated/TLS-protected worker boundary;
- parser request integrity and replay protection;
- bounded PDF/OCR input and work budgets;
- finite container resources;
- per-document and per-image cgroups;
- 384 MiB child memory ceilings;
- zero child swap;
- bounded PIDs;
- OOM-kill and cleanup/readiness regression proof;
- native/parser attack-surface documentation;
- generated malicious/corrupt document regression coverage.

This code is repository/CI evidence. **Production containment acceptance remains open until an exact-`master` guarded deployment runs the host containment verifier on the real production host and preserves sanitized deployed-host evidence.**

### Installed PWA acceptance

Issue #251 remains open. The required Android installed-PWA checklist currently has **10 unrecorded checks**.

Browser, Playwright, emulator, and CI evidence do not replace:

- real Android installed-PWA launch;
- persisted personalization/accessibility behavior;
- on-screen keyboard/viewport behavior;
- mobile/back navigation;
- installed update lifecycle;
- statement picker return;
- security dialogs in the installed context.

iOS remains optional for the current #251 bundle, while issue #258 separately tracks re-testing Safari Add to Home Screen on the current production release.

### External provider and real-world acceptance

Still open where applicable:

- real Google/Apple provider callback/registration/sign-in/linking/account-isolation acceptance;
- controlled Plaid connect/update/reconnect plus Hosted Link human-return observation;
- real-world Plaid payroll/sandbox acceptance for Paycheck Bill Plan issue #293;
- representative controlled PDF/scanned-PDF/JPG/PNG statement lifecycle and semantic/OCR review;
- external alert receipt;
- account-deletion same-release proof;
- controlled reboot proof;
- clean-host recovery against the actual off-host encrypted repository;
- provider-enforced immutable/WORM/Object-Lock-equivalent backup protection.

### Human-only launch gates

`HUMAN-TODO.md` currently identifies launch work that repository automation cannot safely complete:

- required CI/security status checks in the existing `master`/`development` protected-branch ruleset;
- qualified commercial legal/license review;
- the intentional production-release decision needed to collect deployed-host containment evidence.


</details>

## 4.3 Recently completed engineering position

The recent development cycle materially advanced release safety rather than adding speculative product surface.

Important completed slices include:

- FullWorth v2 consumer Web/PWA experience, responsive/mobile navigation, public landing experience, accessibility/readability preferences, offline/public fallback behavior, controlled PWA update flow, and browser-session expiry handling;
- protected Web/BFF sessions with server-side Redis-backed tickets and opaque HttpOnly browser references;
- authentication/session revocation, MFA/recovery, OIDC, strong-reauthentication, and anti-enumeration hardening;
- ownership/module boundary enforcement with zero direct controller cross-owner persistence shortcuts in enforced domains;
- Paycheck Bill Plan implementation through posted-payroll-triggered alerts and Web UX; only real-world Plaid payroll acceptance remains open in issue #293;
- request-cost classification, API/BFF rate limits, request-size/content-type/framing controls, CSP/CSRF defense-in-depth, and sensitive-response no-store protections;
- Stripe webhook replay protection and minimal event-receipt persistence;
- parser/OCR process isolation and OS-enforced resource containment;
- statement/document malicious-input regression corpus;
- Data Protection key lifecycle and restore-permission hardening;
- security-event telemetry, bounded alert aggregation, and incident-response/credential-rotation runbooks;
- pinned GitHub Actions and production/recovery container inputs;
- release SBOM generation and signed build provenance;
- encrypted recovery and restored-asset ownership/permission verification.

AI-derived persistence remains disabled. Deterministic extraction remains the production persistence authority until AI runtime, held-out quality, fallback, resource, rollback, and product-approval gates are all explicitly satisfied.

## 4.4 Production state

Last verified live production release recorded by the current release checkpoint: `422718fad7d05a3729b08d461929d0d60c6761a6` (deploy #25 and authenticated smoke). This documentation-only update did not re-inspect the host or deploy anything. Earlier reports of no running server and older candidates are historical, not the current planning baseline.

The current release/acceptance model must continue to distinguish:

- repository implementation complete;
- exact-head CI/security complete;
- promotion to `master` complete;
- guarded deployment complete;
- deployed-host verification complete;
- provider/device/human acceptance complete;
- private/internal beta complete;
- external beta complete;
- commercial/public launch complete.

The next production deployment should be a deliberately frozen release candidate containing the intended security/document/recovery improvements, not an arbitrary moving `development` head.

## 4.5 Milestone status at a glance

This table summarizes where the roadmap stands without pretending that feature count proves readiness.

| Milestone | Current status | Release interpretation |
| --- | --- | --- |
| 0 — Stabilize integration branch | **Verified source cleanup; follow-up/external gates retained** | #983/#979/#988/#990/#992/#994/#995 integrated with exact-head checks and tree equality; #993 prior handoff. Branches retained, #245 deletion/activation unauthorized. See newest checkpoint/audit. |
| 1 — PWA performance baseline | **Measured baseline; startup correction verified in scope** | #994 repeated slow390px0.216613 and captured movement. #995 persistent-head stylesheet recorded0 in its21-case report, no dropped records/duplicates. Field/device/populated-history/full-interop/SLA acceptance remains open; public/auth asset cost disclosed. |
| 2 — Installed PWA parity / MAUI retirement | **Partially complete** | PWA parity is advanced; Android physical acceptance is open and MAUI has not yet been deliberately retired. |
| 3 — Recurring bill discovery quality | **Core implemented; real acceptance ongoing** | Conservative source-account/currency/monthly-cadence guards are integrated. Real expected-obligation/import/provider accuracy and same-release outcomes remain unproved; code tests do not establish production capability. |
| 4 — Statement intelligence / “why” engine | **Core implemented; acceptance incomplete** | Deterministic ingestion/extraction/matching/change and parser/OCR containment exist. #995 preserves unknown zero-baseline percentage with supported dollar/currency/monthly explanation. Representative same-release statements/OCR and AI-quality acceptance remain open. |
| 5 — Alerts and proactive monitoring | **Core implemented; operational proof incomplete** | Financial/security/provider alerting exists; real destination receipt/noise acceptance remains part of release proof. |
| 6 — Financial Home expansion | **Deferred expansion; existing functionality preserved** | New domains require evidence of retained paid value and healthy economics; first finish MV-01–MV-06. Existing accounts, ledger and bill context remain supported. |
| 7 — Account, privacy, and trust | **Verified response/recovery safeguards; external acceptance retained** | #994 integrates passkey confirmation/no-replay/read-only recovery and EN/ES error/reconnect/security-key surfaces/enlarged headings. Shared nonhome legal navigation is corrected in this follow-up; final proof is in its protected PR. Physical/lifecycle/isolation/recovery/legal acceptance stays separate. |
| 8 — Real production/private-beta acceptance | **Current critical milestone** | This is the main release bottleneck: same-release production, device, provider, recovery, statement and isolation evidence must be completed. |
| 9 — Internal Beta 0 | **Blocked on Milestone 8 evidence** | Do not broaden testing until the release candidate can prove its own critical trust boundaries. |
| 10 — Revenue readiness | **Infrastructure partially complete** | Stripe/entitlement infrastructure exists, but enforcement remains off and lifecycle/legal/economic gates remain. |
| 11 — Trusted external beta | **Not yet entered as a release stage** | Begins only after same-release trust evidence and Internal Beta 0 are acceptable. |
| 12 — Broader launch preparation | **Not complete** | Requires prior beta, operational, legal, recovery, security, provider and product-quality gates. |

## 4.6 Current release philosophy

The project is no longer primarily blocked on “building the app.”

The release-critical problem is now converting a large amount of implemented, CI-verified functionality into **same-release real-world proof**.

Therefore:

- stop adding unrelated product scope while release blockers remain;
- finish release-critical security work;
- freeze a release candidate;
- reconcile and promote deliberately;
- deploy only the exact verified `master` SHA;
- prove critical behavior on that exact deployed release;
- fix failures through the normal development → PR → exact-head CI → promotion → guarded-deploy path;
- only then advance through Internal Beta 0, trusted external beta, revenue rollout, and broader launch.

---

# 5. Roadmap sequencing rules

FullWorth should not attempt every product category at once.

The critical sequence is:

1. Address security/ownership, financial correctness, data-loss and release-critical reliability defects first.
2. Reuse existing open PRs; complete the smallest independent MV-01 trust/first-value slice.
3. Prove same-release production, recovery, provider, statement, device and legal acceptance (MV-02).
4. In parallel where safe, run opt-in problem discovery and establish actual costs (MV-03/04); no private documents without appropriate consent and storage.
5. Complete Internal Beta 0 and a bounded trusted external learning cohort.
6. Prove the full payment lifecycle and offer a small controlled paid pilot only after REVENUE_READINESS.md gates (MV-05).
7. Observe mature second-cycle retention, useful quiet-month monitoring, costs and retained contribution (MV-06).
8. Test one repeatable acquisition channel within an approved budget (MV-07).
9. Expand product breadth or infrastructure only when real customer, load, or operational evidence justifies it.

Calendar windows are planning aids; a failed gate delays dependent work rather than authorizing a shortcut. No large feature wave, MAUI retirement, purchase, merge or production deployment is authorized merely by updating the roadmap.

A lower-priority expansion must not distract from a current P0 security, data-integrity, CI, deployment, or acceptance defect.

---

# 6. Milestone 0 — Stabilize the active integration branch

Priority: P0

Goal: Create a clean, known-good `development` baseline before another large feature wave.

## 6.1 Finish active branches

### Adaptive performance profile

Required:

- ~~ensure branch is still based on current `development`;~~
- ~~require exact-head CI;~~
- ~~fix any localization/resource omissions;~~
- ~~verify settings persistence is device-local by design;~~
- ~~verify Auto does not break when browser hardware/network APIs are missing;~~
- ~~verify lower modes do not remove financial functionality;~~
- ~~verify reduced-motion preference takes precedence where appropriate;~~
- ~~verify transaction-window changes do not alter transaction ordering or security;~~
- ~~verify startup applies the selected/effective profile early enough to avoid visual mode flicker.~~

Exit criteria:

- ~~exact final head green;~~
- ~~no security regression;~~
- ~~no browser console errors;~~
- ~~clear Settings explanation;~~
- ~~merge to `development`.~~

### Cleanup PR #155

Required:

- ~~wait for exact-head CI;~~
- ~~merge only if green;~~
- ~~do not remove MAUI itself as part of this cleanup.~~

## 6.2 Branch hygiene

Target long-term steady-state branch list:

- `master`;
- `development`;
- a small number of active feature/fix branches;
- temporary release branch only when justified.

Delete stale merged source branches after they are no longer needed for an open PR.

Recommended repository setting:

- enable automatic deletion of head branches after PR merge if GitHub repository policy allows it.

Do not delete:

- `master`;
- `development`;
- branch used by an open PR;
- branch containing unmerged work;
- branch needed for an active release incident until recovery is complete.

## 6.3 Documentation hygiene

Keep:

- `FULLWORTH_CONTEXT.md` until continuation tooling no longer depends on the legacy filename;
- this roadmap;
- operational/recovery documentation that is actively referenced;
- revenue-readiness documentation;
- AI corpus safety documentation.

Remove or update:

- ~~stale TODO files;~~
- ~~obsolete launch profiles;~~
- ~~unused assets;~~
- old instructions that point to nonexistent branches or completed milestones.

### Exit gate for Milestone 0

Do not call this milestone complete until:

- `development` has no known failing CI;
- active branches are understood;
- no stale planning document contradicts current work;
- performance-profile work is either merged or intentionally deferred with a documented reason.

---

# 7. Milestone 1 — PWA performance baseline

Priority: P0

Goal: Make the installed FullWorth PWA feel fast enough that MAUI startup/performance is no longer a reason to keep a separate native UI.

## 7.1 Startup performance

Measure and improve:

- first navigation to `/app`;
- authenticated app-shell render time;
- time until primary content is readable;
- layout shift during initial load;
- JS module-loading overhead;
- CSS processing;
- interactive-server connection/reconnection behavior;
- standalone-installed-PWA launch;
- normal-browser launch;
- slow-network behavior.

Avoid “performance improvements” that merely hide latency with longer splash/loading screens.

## 7.2 CSS and visual rendering

Continue auditing:

- duplicate stylesheet loads;
- route-level stylesheet injection;
- expensive backdrop filters;
- large shadows;
- unnecessary animation;
- layout invalidation;
- mobile navigation transitions;
- skeleton dimensions that shift when content loads.

Performance modes may tune presentation cost, but the default design must remain polished without requiring High mode.

## 7.3 Blazor render control

Audit every authenticated primary page for:

- unnecessary `StateHasChanged()`;
- data sorting/filtering repeated during render;
- repeated JS interop;
- repeated module imports;
- repeated expensive computed properties;
- event handlers that trigger extra renders;
- data reloads triggered by navigation when existing circuit state could safely be reused.

Financial data must not be moved into unsafe browser persistence merely to avoid server fetches.

## 7.4 Data-window strategy

Large list pages should have explicit bounded windows.

Transactions:

- ~~Efficiency: small window;~~
- ~~Balanced: medium window;~~
- ~~High: full current supported window;~~
- ~~Auto: selected based on available device/network hints.~~

Long-term improvement:

- add server-side pagination or cursor-based continuation so a user can access deeper history without loading all rows at once.

## 7.5 Performance metrics

Create a lightweight performance-budget document or tests covering:

- initial CSS/JS asset count;
- route-level extra stylesheet count;
- maximum initial transaction rows;
- maximum initial alert rows;
- repeated JS interop count for key routes;
- service-worker cache boundary.

Do not introduce invasive analytics solely for internal performance measurement if local/browser measurement can answer the question.

### Exit gate for Milestone 1

- installed PWA launch is subjectively and measurably responsive on a mid-range Android device;
- no visible route-level CSS flash on primary authenticated navigation;
- no known repeated render/interop hot path on Overview, Bills, Bill Detail, Activity, Account, Transactions, Settings;
- ~~lower performance mode materially reduces presentation/list workload;~~
- ~~no financial cache boundary weakened.~~

---

# 8. Milestone 2 — Installed PWA parity and MAUI retirement

Priority: P0/P1

Goal: Prove `FullWorth.Web` can become the single primary customer client.

## 8.1 Required parity matrix

The installed PWA must verify all of the following before MAUI removal.

### Authentication

- registration;
- email confirmation;
- login;
- logout;
- token refresh through BFF;
- expired-session behavior;
- password reset;
- two-factor authentication;
- recovery codes;
- external identity linking/sign-in where configured;
- safe error messages.

### Plaid

- new bank connection;
- hosted-link popup behavior;
- successful return to app;
- account/transaction synchronization;
- RequiresAttention handling;
- update-mode reconnect;
- disconnected-bank handling;
- no provider/access token exposure.

### Transactions

- current transaction list;
- account filter;
- search;
- pending/posted display;
- refresh;
- performance-profile load size;
- empty/error states;
- mobile scrolling.

### Bills

- recurring Bill Stream list;
- current amount;
- prior average;
- monthly delta;
- annualized impact;
- change state;
- provider logo/fallback;
- bill detail navigation.

### Bill detail and statements

- statement upload;
- PDF/JPG/JPEG/PNG picker behavior on mobile;
- upload progress/status;
- terminal state handling;
- extracted/history display;
- change explanation;
- evidence visibility;
- retry/error behavior.

### Activity

- alerts load;
- mark read;
- dismiss;
- attention filter;
- unread filter;
- empty states;
- mobile navigation.

### Account

- bank accounts;
- connections;
- reconnect;
- disconnect;
- export;
- privacy route;
- deletion flow;
- action confirmation and errors.

### Settings/security

- timestamp mode;
- device performance profile;
- password change;
- email change;
- 2FA setup;
- recovery-code regeneration;
- authenticator replacement;
- 2FA disable;
- provider linking;
- safe dialogs;
- no raw technical exception display.

### Platform behavior

- install on Android;
- install on supported desktop browsers;
- iOS Add to Home Screen flow;
- standalone detection;
- icon quality;
- safe-area layout;
- back navigation;
- hamburger/menu close behavior;
- bottom navigation;
- keyboard resize behavior;
- file picker;
- theme behavior;
- localization;
- reconnection after temporary network loss;
- update/service-worker behavior.

## 8.2 PWA update strategy

Requirements:

- ~~safe service-worker update;~~
- ~~no stale authenticated document cache;~~
- current deployment picked up predictably on the real installed-device acceptance pass;
- ~~generic offline page remains truthful;~~
- ~~user is not trapped in an obsolete app shell.~~

## 8.3 MAUI cutover decision

MAUI removal must be a deliberate milestone, not cleanup-by-accident.

Before removal:

- parity matrix complete;
- Android installed-PWA experience accepted;
- no native-only required feature identified;
- production/support plan updated;
- CI changed intentionally;
- README updated;
- solution/project references updated;
- native-only secure-storage compatibility evaluated before deleting legacy key logic;
- any app-store requirement explicitly considered.

After approval:

1. create dedicated `platform/remove-maui` branch;
2. remove MAUI project from solution;
3. remove MAUI-only source/resources/platform folders;
4. remove MAUI Android CI job;
5. remove native-only tests/configuration that no longer protect a real surface;
6. update README and roadmap;
7. require full remaining CI/container/recovery gate;
8. do not rename persistent compatibility identifiers in the same PR.

### Exit gate for Milestone 2

- FullWorth Web/PWA is the supported customer client;
- MAUI is either removed or intentionally retained only for a documented remaining requirement;
- no feature exists solely in MAUI;
- CI no longer spends time building unused native UI after formal retirement.

---

# 9. Milestone 3 — Recurring bill discovery quality

Priority: P1

Goal: Make recurring-bill detection trustworthy enough that users do not need to manually correct FullWorth constantly.

## 9.1 Merchant normalization

Continue deterministic normalization for:

- bank prefixes/suffixes;
- debit/check-card noise;
- recurring/autopay markers;
- transaction reference identifiers;
- location suffixes;
- provider-specific payment descriptors.

Must preserve meaningful merchant identity:

- digit-containing brands;
- legitimate short tokens;
- provider distinctions that matter.

Testing:

- positive normalization fixtures;
- false-merge fixtures;
- merchant names with digits;
- transaction reference noise;
- provider aliases.

## 9.2 Cadence model

Current monthly-only assumptions should evolve into explicit recurrence classes.

Target classes:

- weekly;
- biweekly;
- monthly;
- approximately monthly;
- every 2 months where support is justified;
- quarterly;
- semiannual;
- annual;
- irregular but predictably recurring;
- unknown.

Do not force a transaction series into a recurrence type when evidence is weak.

## 9.3 Missed-period tolerance

Handle:

- skipped billing month;
- statement timing differences;
- weekend/holiday shifts;
- pending-to-posted date movement;
- provider rebilling;
- temporary pause.

## 9.4 Amount behavior

Model:

- fixed amount;
- narrow-variable amount;
- usage-driven variable amount;
- promotional period;
- one-time spike;
- fee addition;
- discount removal.

Use deterministic statistics and explicit thresholds.

## 9.5 Duplicate Bill Stream prevention

Prevent duplicate recurring streams created by:

- merchant descriptor drift;
- account sync replay;
- provider rename;
- statement attachment before merchant normalization converges;
- multiple accounts paying the same provider.

Duplicate prevention must never merge genuinely separate obligations simply because provider text is similar.

## 9.6 Discovery confidence

Each candidate Bill Stream should have an explainable confidence basis.

Example evidence:

- number of matching posted transactions;
- interval consistency;
- amount consistency;
- normalized merchant consistency;
- provider/statement evidence.

Avoid presenting a single opaque AI confidence number as truth.

### Exit gate for Milestone 3

- common monthly subscriptions detect reliably;
- annual/quarterly cadence no longer gets incorrectly forced into monthly;
- duplicate stream creation has regression tests;
- low-confidence recurrence is labeled or withheld rather than asserted.

---

# 10. Milestone 4 — Statement intelligence and “why” engine

Priority: P1

Goal: Turn provider statements into reliable evidence explaining bill changes.

## 10.1 Ingestion pipeline

Maintain the pipeline:

Upload
→ secure storage
→ classification
→ text/OCR extraction
→ structured deterministic extraction
→ candidate AI extraction where enabled
→ validation
→ Bill Stream matching
→ historical comparison
→ change detection
→ explanation
→ alert.

Every stage must have:

- explicit state;
- bounded failure behavior;
- retry rules where appropriate;
- ownership;
- safe user-facing status.

## 10.2 Extraction quality

Target fields:

- provider;
- account-safe identifier/mask where permitted;
- statement period;
- statement date;
- due date;
- total amount;
- previous balance;
- payments/credits where supported;
- taxes;
- fees;
- discounts;
- promotions;
- service/package line items;
- usage charges;
- one-time adjustments.

Do not pretend unsupported providers have provider-specific precision.

## 10.3 OCR

Validate representative:

- clean digital PDF;
- scanned PDF;
- low-contrast scan;
- JPG;
- PNG;
- rotated image if supported;
- multi-page statement;
- statement with dense tables.

OCR extraction must remain bounded and must not leak raw statement text into logs.

## 10.4 Bill Stream matching

Matching hierarchy should prefer deterministic signals.

Potential signals:

- normalized provider;
- transaction history;
- amount range;
- account-safe identifier;
- billing dates;
- known connection/provider metadata.

Require adequate evidence before automatic attachment.

Ambiguous match:

- do not attach automatically;
- preserve statement securely;
- expose truthful review state if user action is supported.

## 10.5 Historical comparison

Compare structured statements deterministically.

Examples:

`$79.99 → $104.99`

`+$25/month`

`+$300/year`

Potential component explanation:

- promotion expired: +$20;
- new fee: +$5.

Arithmetic must come from deterministic code.

## 10.6 Change taxonomy

Target reason types:

- promotion expired;
- discount removed;
- fee added;
- fee increased;
- plan/service price increased;
- tax/regulatory charge changed;
- usage increased;
- one-time charge;
- credit/refund applied;
- service/package changed;
- unknown/insufficient evidence.

A statement may contain multiple simultaneous reasons.

## 10.7 Explanation quality

Explanation order:

1. What changed?
2. How much?
3. Annualized impact where meaningful.
4. Why FullWorth believes it changed.
5. Supporting statement evidence.
6. Confidence/uncertainty.

Never invent a cause simply because the amount changed.

### Exit gate for Milestone 4

- representative provider documents parse with known accuracy;
- explanations can trace back to structured evidence;
- multi-factor changes are supported;
- unknown explanations stay unknown;
- cross-user statement access remains impossible.

---

# 11. Milestone 5 — Alerts and proactive monitoring

Priority: P1/P2

Goal: FullWorth should proactively surface material events without becoming noisy.

## 11.1 Alert types

Core:

- meaningful bill increase;
- new recurring bill discovered;
- upcoming due date where evidence exists;
- connection needs attention;
- statement processing failure requiring action;
- major fee/new charge;
- subscription/recurrence anomaly.

Later:

- recurring bill disappeared;
- unusually high variable bill;
- renewal approaching;
- duplicate charge candidate.

## 11.2 Alert quality rules

Each alert should answer:

- what happened;
- amount;
- monthly/annual impact where appropriate;
- provider;
- date;
- why;
- confidence/evidence;
- action if needed.

## 11.3 Noise control

Prevent:

- repeated alerts for same event;
- alerts based only on pending transactions unless designed explicitly;
- tiny changes below configured materiality threshold;
- multiple alerts from the same statement comparison.

## 11.4 Notification channels

Start with a low-maintenance channel.

Candidate sequence:

1. in-app Activity;
2. email;
3. optional push once PWA push/support requirements are justified.

Notification preference requirements:

- category-level opt-in/out;
- unsubscribe;
- security notifications remain separate from marketing;
- no sensitive financial content in lock-screen-visible push unless explicitly designed and reviewed.

### Exit gate for Milestone 5

- meaningful change produces one understandable alert;
- alert state is idempotent;
- read/dismiss works;
- no unsafe sensitive notification content;
- notification failure does not corrupt financial state.

---

# 12. Milestone 6 — FullWorth Financial Home expansion

Priority: Deferred expansion, after MV-01–MV-06 evidence

Goal: Expand from bill monitoring into a broader financial-life overview without turning FullWorth into a generic cluttered budget dashboard.

The Financial Home must remain change-first. Its primary job is to answer "What changed, what needs attention, and why?" before showing secondary balances or analytics.

This milestone contains proposed product direction and should be validated with user feedback before every subfeature becomes a commitment. A proposed subfeature is not strategic merely because a competitor offers it; it should strengthen monitoring, understanding, retention, or paid value.

## 12.1 Financial Home

Potential top-level summary:

- connected cash/bank accounts;
- recurring monthly commitments;
- recent important changes;
- upcoming known charges;
- connection health;
- recent income/outflow context;
- annualized cost changes.

The home screen should remain action-oriented.

Avoid dozens of small KPI cards.

## 12.2 Cash-flow awareness

Potential deterministic summaries:

- posted inflow;
- posted outflow;
- recurring obligations;
- known upcoming bill load;
- month-to-date comparison.

Do not market estimates as guaranteed future cash flow.

## 12.3 Net-worth direction

Only pursue if reliable asset/liability data is available.

Requirements before launch:

- explicit account-type support;
- stale-balance handling;
- timestamp visibility;
- liability sign conventions;
- no double counting;
- manual asset support only if maintenance burden is acceptable.

## 12.4 Subscription center

Build on Bill Streams rather than creating a second recurring-charge model.

Potential features:

- active subscriptions;
- annual vs monthly billing;
- next expected charge;
- price-change history;
- estimated yearly cost;
- cancellation/help link only when verified.

Do not claim FullWorth can cancel something unless the product actually performs the cancellation.

## 12.5 Spending insights

Only add insights that can be made accurately.

Examples:

- recurring vs non-recurring outflow;
- merchant trend;
- major month-over-month movement.

Avoid forcing FullWorth into manual envelope budgeting unless customer evidence justifies it.

## 12.6 Debt/liability view

Possible later surface:

- linked liability balance;
- APR where source supports it;
- payment due;
- minimum payment;
- interest cost.

Do not provide fabricated APR/payment data.

### Exit gate for Milestone 6

- expansion solves a customer problem demonstrated by the validated segment, rather than merely strengthening a broad slogan;
- bill-change intelligence remains prominent;
- no duplicate financial truth models;
- each feature has a reliable data source and freshness model.

---

# 13. Milestone 7 — Account, privacy, and trust experience

Priority: P1/P2

Goal: Security should feel premium and understandable rather than like an admin portal.

## 13.1 Settings structure

Target sections:

- Account;
- Security;
- Appearance;
- Performance;
- Notifications;
- Privacy;
- Data/export;
- Connected sign-in methods.

Avoid giant permanent credential forms.

Sensitive inputs appear only during the action that needs them.

## 13.2 ~~Performance preference~~

Document clearly:

- ~~Auto is recommended;~~
- ~~Efficiency is for older devices/slower networks;~~
- ~~Balanced is moderate;~~
- ~~High enables the richest presentation and larger initial data windows.~~

~~Preference is per device unless product requirements deliberately change.~~

## 13.3 Privacy center

Explain:

- what transaction data is used for;
- what statement data is used for;
- what is stored;
- how deletion works;
- export;
- bank disconnect;
- AI boundaries;
- retention where applicable.

## 13.4 Account deletion

Maintain:

- reauthentication;
- 2FA where required;
- staff-role safeguards;
- Plaid revoke-first behavior;
- owned-data erasure;
- crash-safe statement cleanup;
- no cross-user impact.

### Exit gate for Milestone 7

- security actions are clear and safe;
- technical exceptions do not surface raw;
- user can export, disconnect, and delete;
- privacy language matches implementation.

---

# 14. Milestone 8 — Real production/private-beta acceptance

Priority: P0

Goal: Convert code-level confidence into real environment evidence.

This is one of the most important milestones in the roadmap.

Passing CI is not enough.

## 14.1 Authenticated browser/BFF smoke

Against the exact deployed release:

- login;
- 2FA if enabled;
- Overview;
- Bills;
- Bill Detail;
- Activity;
- Account;
- Transactions;
- Settings;
- export;
- logout.

Confirm:

- tokens not exposed;
- no-store behavior;
- session refresh;
- expired session failure is safe.

## 14.2 Direct API smoke

Using controlled credentials and secret-file handling:

- authenticated reads;
- authorized mutations;
- ownership;
- rate limits;
- invalid auth.

## 14.3 Objective cross-user isolation proof

Use two controlled users.

Create real owned resources for user A.

Verify user B receives 404/appropriate denial for foreign:

- Bill Stream;
- statement upload/status/download;
- alerts if identifier-accessible;
- account/connection resource where applicable.

Do not use guessed fake IDs as the only isolation evidence.

## 14.4 Plaid observation

Human/provider evidence:

- Hosted Link opens;
- successful institution connection;
- return flow;
- Active status;
- sync;
- update-mode reconnect;
- attention handling;
- disconnect/revoke where safe in controlled test.

## 14.5 Statement observation

Use controlled representative files with known facts.

Verify:

- field extraction;
- OCR;
- provider match;
- comparison;
- explanation;
- alert;
- ownership.

## 14.6 Account deletion proof

Use a disposable account.

Verify:

- required reauthentication;
- provider disconnect/revoke;
- deletion;
- credentials no longer authenticate;
- data no longer accessible.

## 14.7 Recovery proof

Run clean-host restore using actual off-host repository.

Verify together:

- database;
- statements;
- Data Protection keys;
- correct release;
- protected Plaid data decryptability;
- statement file consistency.

## 14.8 Immutable backup proof

Configure provider-enforced protection:

- Object Lock;
- WORM;
- immutable snapshot;
- append-only equivalent.

Prove an application-host compromise cannot trivially erase all recovery points.

## 14.9 External alerts

Observe real receipt at both intended destinations where applicable.

Do not treat script success as proof of receipt.

## 14.10 Legal review

Obtain qualified review of the exact Terms/Privacy version that will be shown to external testers/users.

### Exit gate for Milestone 8

Every required artifact must correspond to the same intended release or have an explicitly documented relationship.

No synthetic “proof” may substitute for a human/provider/real-host gate.

---

# 15. Milestone 9 — Internal Beta 0

Priority: P0/P1

Goal: Use FullWorth for real controlled bills before inviting external beta users.

## 15.1 Tester population

Start with a very small controlled group.

Expected:

- owner/internal account;
- optionally a second controlled tester for isolation/real-world diversity.

## 15.2 Beta scenarios

Track:

- time to first bank connection;
- time to first recurring Bill Stream;
- missed bills;
- false recurring bills;
- duplicate Bill Streams;
- wrong provider names;
- wrong amounts;
- wrong cadence;
- incorrect change reasons;
- statement parsing failure;
- connection-attention accuracy;
- useful vs noisy alerts.

## 15.3 Trust metrics

Create explicit quality measures:

- recurring detection precision;
- recurring detection recall;
- duplicate-stream rate;
- statement field accuracy;
- explanation support rate;
- unknown explanation rate;
- false alert rate;
- missed material change rate;
- time from sync to surfaced change.

### Exit gate for Milestone 9

Do not invite broader testers until the product can reliably explain its own mistakes and uncertainty.

---

# 16. Milestone 10 — Revenue readiness

Priority: P2

Goal: Charge only after FullWorth demonstrates trustworthy core value and the payment lifecycle is verified.

## 16.1 Keep enforcement off initially

Maintain:

`BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED=false`

until rollout gates pass.

## 16.2 Offer design

Decide:

- monthly price;
- annual price;
- billing currency;
- trial policy if any;
- refund/support policy;
- features included;
- beta grandfathering if applicable.

Do not build excessive pricing complexity before demand exists.

## 16.3 Stripe configuration

Verify:

- ~~Product;~~
- ~~monthly Price;~~
- ~~annual Price;~~
- ~~webhook;~~
- ~~Customer Portal;~~
- cancellation;
- payment-method management;
- tax configuration;
- restricted key feasibility.

## 16.4 Lifecycle proof

Controlled live/test-mode flow as appropriate:

- ~~checkout created;~~
- ~~payment succeeds in the configured sandbox flow;~~
- correct configured Price grants entitlement;
- unrelated Price does not;
- portal loads;
- cancellation updates;
- webhook retry is idempotent;
- failed/past-due state handled;
- local reconciliation matches provider state.

## 16.5 Enforcement rollout

Suggested stages:

1. billing integration enabled, enforcement off;
2. InternalTester cohort;
3. BetaTester cohort;
4. broader cohort;
5. All only after review.

Permanent safety exemptions should remain for essential user rights such as:

- account deletion;
- bank disconnect;
- data export;
- subscription recovery.

## 16.6 Business economics and scale proof

Revenue readiness is not complete merely because checkout works.

Once paid rollout begins, measure:

- free → paid conversion;
- trial → paid conversion if trials are used;
- monthly and annual paid retention;
- logo and revenue churn;
- realized ARPU;
- gross margin;
- payment-processing cost;
- Plaid/data-provider cost per active user;
- compute/storage cost per active user;
- support cost per active user;
- customer acquisition cost by channel;
- payback period;
- lifetime-value assumptions using real cohort evidence.

Translate the long-term business goal into subscriber economics:

`gross ARR = paying subscribers × realized average monthly subscription revenue × 12`

Illustrative scale only:

- 10,000 payers at an $8 realized monthly average ≈ $960,000 gross ARR;
- 25,000 payers at an $8 realized monthly average ≈ $2.4 million gross ARR;
- 50,000 payers at an $8 realized monthly average ≈ $4.8 million gross ARR.

These examples are not price targets or forecasts. They make clear that retention and repeatable acquisition matter more than raw registrations.

Do not scale paid acquisition until FullWorth has evidence of trustworthy core value, meaningful retention, and acceptable unit economics.

### Exit gate for Milestone 10

- product value proven;
- payment lifecycle proven;
- support/refund path exists;
- legal/tax requirements addressed;
- enforcement fail-safe verified.

---

# 17. Milestone 11 — Trusted external beta

Priority: P2

Goal: Invite a small outside group without creating a support/security crisis.

## 17.1 Initial cohort

Start approximately 3–5 trusted testers.

Collect:

- device/browser;
- institution/provider mix;
- bill types;
- setup friction;
- detection misses;
- explanation errors;
- perceived value;
- notification noise.

## 17.2 Support tooling

Need:

- safe user identifier;
- connection-health diagnostics without secrets;
- statement processing status;
- release identifier;
- correlation IDs;
- ability to distinguish data issue from UI issue.

Never build “support access” that lets staff browse arbitrary customer financial evidence.

## 17.3 Feedback taxonomy

Classify:

- onboarding;
- performance;
- bank connection;
- transaction sync;
- recurring detection;
- statements;
- explanation;
- alerts;
- account/security;
- billing;
- visual polish.

### Exit gate for Milestone 11

- no open P0 security/data-loss issue;
- recurring-detection quality acceptable;
- statement explanations useful;
- support burden understood;
- recovery and monitoring proven.

---

# 18. Milestone 12 — Broader launch preparation

Priority: P2/P3

Goal: Prepare for growth without prematurely over-engineering.

## 18.1 Reliability

Define targets for:

- API availability;
- Web availability;
- readiness monitoring;
- sync success;
- statement-processing success;
- alert generation;
- backup freshness.

## 18.2 Observability

Add safe structured telemetry:

- correlation ID;
- release ID;
- operation type;
- duration;
- safe error category;
- provider/institution identifier only where privacy policy permits and risk is reviewed.

Never include:

- raw statement text;
- tokens;
- full account numbers;
- passwords;
- recovery codes;
- private webhook URLs.

## 18.3 Capacity

Measure before scaling:

- API CPU/memory;
- PostgreSQL connections;
- DB query latency;
- transaction count;
- Bill Stream count;
- statement processing time;
- OCR resource use;
- storage growth.

## 18.4 Migration architecture

Current startup migrations imply one API instance.

Before multi-instance scale:

- move migrations to explicit release job;
- ensure only one migration runner;
- validate rollback/recovery strategy;
- keep deployment fail-closed.

## 18.5 Background processing

As volume grows, evaluate:

- job queue;
- retry policy;
- dead-letter behavior;
- idempotency;
- concurrency limits;
- OCR isolation;
- Plaid sync scheduling.

Do not introduce distributed complexity before metrics justify it.

---

# 19. AI-assisted bill intelligence and model evaluation

Priority: P2 for isolated evaluation; production use remains gated.

Status: Qwen3-4B is the first pinned local evaluation candidate. Runtime and quality acceptance are incomplete. No AI-derived persistence or production activation is approved.

Goal: Measure whether a locally served, externally trained model improves statement candidate extraction over FullWorth's deterministic parser while keeping all financial and security decisions deterministic.

The active direction replaces the earlier plan to train a FullWorth model from scratch. The superseded first-party tokenizer/decoder/initializer/checkpoint/training implementation and its dedicated tests have been removed from the active product tree rather than carried into release. Do not reintroduce that path as product work without a new, evidence-backed architecture decision.

The first evaluation artifact is recorded in `deploy/ai-models/qwen3-4b-q4_k_m.manifest`:

- Repository: `Qwen/Qwen3-4B-GGUF`
- Revision: `a9a60d009fa7ff9606305047c2bf77ac25dbec49`
- File: `Qwen3-4B-Q4_K_M.gguf`
- Size: `2,497,280,256` bytes
- SHA-256: `7485fe6f11af29433bc51cab58009521f205840f5b4ae3a32fa7f92e8534fdf5`
- License identifier recorded by the manifest: `Apache-2.0`
- Runtime alias: `fullworth-local`

The model file is not committed to Git. Its manifest, exact hash/size verifier, and example configuration are repository-controlled. Artifact provenance and license notices must remain tied to the exact revision and file actually used.

## 19.1 Deterministic and security boundaries

- Treat model output and all document text as untrusted candidate data. Source excerpts must match the supplied extracted/OCR text.
- The model cannot choose a user, select resources, authorize access, perform arithmetic, write financial records, compare historical bills, set thresholds, or decide alerts.
- Preserve module ownership contracts, `UserId + resource ID` checks, secure storage, no-store boundaries, and the absence of account/provider credentials and physical storage paths from model inputs and outputs.
- Keep the API/BFF as the only product-facing path. Browser and MAUI clients must not call the model runtime directly.
- Preserve explicit uncertainty and deterministic-only fallback. Never silently send a failed local inference request to another AI provider.

Exit gate: contract and regression tests prove model output cannot cross ownership, persistence, arithmetic, or alert-decision boundaries.

## 19.2 Isolated local runtime

- Run the pinned llama.cpp server only through the development/evaluation Compose profile, bound to host loopback and an internal container network.
- Require the separate local API key, exact approved model SHA-256 and size, and the pinned runtime image digest before startup.
- Keep model weights outside Git, mount them read-only, and retain the current container confinement and bounded-resource settings.
- The runtime health/authentication smoke proves service availability and request protection only. It does not establish extraction accuracy.
- Do not change production Compose or production AI flags as part of local evaluation setup.

Exit gate: the exact model and runtime artifacts pass their manifests, and an authenticated local structured-output smoke succeeds without exposing output or secrets in logs.

## 19.3 Private evaluation corpus and ground truth

- Keep statement files, extracted text, labels, model responses, and case-level results outside Git.
- Use synthetic or explicitly authorized representative documents. Product processing permission does not itself authorize model evaluation or training use.
- Separate evaluation and held-out cases by document and provider to reduce leakage.
- Preserve reviewer-approved expected fields, line items, supported evidence excerpts, ambiguity, and unknown labels.
- Minimize identifiers before inference. Never include full account numbers, credentials, or unnecessary personal data.

Measure provider coverage, field precision/recall, unsupported candidate rate, evidence support, abstention/unknown behavior, deterministic-baseline comparison, failures, latency, and resource use. Do not publish case-level data in CI logs or repository artifacts.

Exit gate: the corpus has documented authorization/provenance and reviewed ground truth; secret/private inputs remain outside GitHub.

## 19.4 Evaluation thresholds

Set numerical acceptance thresholds before running a held-out benchmark. Include at least:

- correctness for amount, dates, currency, and supported line items;
- precision/recall and candidate coverage;
- source-excerpt fidelity and unsupported-claim rate;
- uncertainty/abstention on absent or ambiguous facts;
- false explanation/false alert behavior;
- latency, memory, and CPU/GPU use.

Compare the local model to the deterministic extraction baseline. A result is useful only if it improves a defined task without weakening evidence or safety. Do not claim model quality from a health check, a single hand-picked statement, a schema-valid response, or synthetic CI fixtures.

## 19.5 Actual-model benchmark

- First prove the pinned model starts and completes a synthetic structured-output smoke through the same schema-constrained API shape used by the extractor.
- Then run the authorized private corpus offline with the pinned model/runtime and the committed deterministic scorer. Record only aggregate metrics, model/runtime manifest identifiers, and safe run metadata in repository-visible results.
- Inspect representative field-level errors privately before changing prompts, schema, model size, or extraction behavior.
- Consider a larger model only when the measured 4B errors justify its added storage, latency, and resource cost.

Exit gate: reproducible held-out measurements meet the thresholds from 19.4 and show a useful improvement over deterministic extraction without unsupported evidence claims.

## 19.6 Product integration and rollout

- Keep local and external provider paths disabled by default unless explicitly configured for an isolated evaluation.
- Shadow output remains non-persistent and cannot change the statement or bill state.
- Any later user-facing explanation must be composed from validated evidence and deterministic amounts, with clear uncertainty and authorized evidence references.
- Production serving requires a separately reviewed runtime, artifact integrity and provenance, least-privilege network boundaries, quotas/deadlines, overload behavior, monitoring, rollback, and kill switch.
- Provider outages return deterministic results or a clear unavailable/unknown state. No provider fallback is allowed unless separately reviewed and deliberately implemented.

Exit gate: exact-head CI, security review, held-out quality evidence, resource/load tests, failure/rollback drills, and separate product approval pass before production activation. Passing evaluation does not turn on AI-derived persistence.

## 19.7 Privacy, retention, and observability

- Define separate access and retention rules for raw documents, extracted text, candidates, explanations, evaluation results, caches, and backups.
- Keep all model prompts/responses containing financial data out of logs. Emit metadata-only diagnostics such as model/runtime versions, safe correlation ID, latency, resource use, and rejection category.
- Make account deletion, corpus withdrawal, retention expiry, backup reconciliation, and incident response cover AI evaluation artifacts.
- Do not claim a deleted source document can be removed from an already-trained model; the active plan does not authorize training on customer financial data.

Exit gate: reviewed privacy/retention controls and tests cover the full evaluation and inference lifecycle.
# 20. Cross-cutting testing roadmap

## 20.1 Unit tests

Required for deterministic:

- normalization;
- cadence;
- amount math;
- annualization;
- comparison;
- reason classification;
- ownership helpers;
- path validation;
- provider URL validation;
- subscription state.

## 20.2 Integration tests

Focus on:

- EF query translation;
- ownership;
- composite relationships;
- API authorization;
- BFF refresh;
- antiforgery;
- headers;
- upload lifecycle;
- delete lifecycle;
- Stripe webhook idempotency.

## 20.3 Browser tests

Highest-value future browser automation:

- login;
- app navigation;
- menu close;
- reconnect;
- transaction filtering;
- statement upload;
- settings dialogs;
- performance mode;
- mobile viewport.

Do not rely exclusively on browser automation for provider behaviors like real Plaid Hosted Link.

## 20.4 Regression policy

Every production defect should receive:

- focused regression test where practical;
- smallest safe fix;
- exact-head CI;
- no unrelated refactor in emergency fix.

---

# 21. Database roadmap

## 21.1 Query performance

Continue reviewing:

- transaction list indexes;
- Bill Stream metrics;
- detail-page round trips;
- connection-health queries;
- discovery hot path;
- statement history queries.

Index additions must be justified by real query shape.

Avoid index bloat.

## 21.2 Ownership constraints

Audit every user-owned relationship.

Priority entities:

- BankConnection;
- BankAccount;
- BankTransaction;
- BillStream;
- BillStatement;
- StatementUpload;
- BillAlert;
- subscription/entitlement state where user-owned.

## 21.3 Data lifecycle

Define:

- transaction retention;
- removed transaction behavior;
- statement deletion;
- account deletion;
- restored-backup deletion reconciliation.

---

# 22. UX roadmap

## 22.1 Navigation

Primary mobile navigation should expose only the most-used sections.

Suggested core:

- Overview/Home;
- Bills;
- Activity;
- Account.

Everything else belongs in contextual settings or hamburger/secondary navigation.

## 22.2 Financial hierarchy

On a bill change:

Primary:
`$79.99 → $104.99`

Secondary:
`+$25/month`

`+$300/year`

Then:
`Promotion expired +$20`

`New fee +$5`

Then evidence.

## 22.3 Loading states

Skeletons must reserve realistic space.

Avoid:

- content jumps;
- spinner-only blank screens;
- full-page reload appearance during simple filter changes.

## 22.4 Empty states

Explain:

- what is missing;
- why;
- what the user can do;
- whether waiting for sync is expected.

## 22.5 Errors

User errors should be human-readable.

Do not expose raw:

- `HttpRequestException`;
- stack trace;
- internal endpoint;
- provider payload;
- path;
- secret.

---

# 23. Accessibility roadmap

Required:

- keyboard navigation;
- visible focus;
- semantic buttons/links;
- dialog focus handling;
- labels;
- sufficient contrast;
- text zoom;
- reduced motion;
- touch target sizing;
- screen-reader-compatible status/error messages.

Performance mode must not be used as an excuse to remove accessibility behavior.

---

# 24. Localization roadmap

Maintain current localization architecture.

Before broader launch:

- audit strings added during recent FullWorth rename;
- performance-profile strings;
- security settings;
- statement states;
- alert reasons;
- bill-change reasons;
- subscription/billing copy.

Do not hardcode customer-visible English strings into otherwise localized surfaces unless intentionally temporary and tracked.

---

# 25. Release engineering roadmap

## 25.1 Normal development

Flow:

feature/fix branch
→ PR to `development`
→ exact-head CI
→ merge only green.

## 25.2 Release

`development`
→ release/promotion PR to `master`
→ exact-head CI
→ merge
→ verify `master` release
→ guarded production deploy
→ production verification
→ real acceptance where needed.

## 25.3 Do not

- deploy feature branch;
- merge failing head;
- reuse old CI result after head changes;
- claim release is live because PR merged;
- modify production manually to “catch it up.”

---

# 26. Definition of Done by work type

## UI feature

Done only when:

- responsive;
- accessible;
- loading/empty/error complete;
- localization considered;
- mobile tested;
- no fake action;
- relevant tests pass;
- CI green.

## API endpoint

Done only when:

- auth correct;
- ownership correct;
- rate-limit category considered;
- no-store/security headers through API/BFF where applicable;
- DTO does not leak secrets/paths;
- tests;
- CI green.

## Database change

Done only when:

- migration committed;
- pending-model check clean;
- ownership constraints considered;
- query impact considered;
- rollback/recovery risk reviewed;
- CI green.

## Statement feature

Done only when:

- ownership;
- storage safety;
- signature/type/size;
- status transitions;
- no raw text logging;
- failure behavior;
- tests;
- CI green.

## Production feature

Done only when:

- code complete;
- exact-head CI;
- guarded deploy;
- runtime verification;
- provider/human acceptance where required.

---

# 27. Product metrics roadmap

The paid-pilot scorecard below supersedes the earlier activation/coverage/engagement list as the primary commercial decision framework. Existing quality and monitored-state measures remain diagnostics, not discarded evidence. This is proposed instrumentation, not measured performance.

## 27.1 Three primary outcomes

1. **Verified first value within seven days.** Denominator: unique eligible pilot users whose first live processing consent occurs in the cohort window, including later link/sync failures. Define supported-region/product eligibility before outcomes. Numerator: within 7 × 24 hours, users review a useful watchlist/comparison with coverage visible and confirm the intended job is answered, with no unresolved critical error identified by pilot review. A click or successful bank link alone is a weaker proxy. Drivers: first usable data retrieval and time to understandable result. Show signup-to-consent separately so trust refusals remain visible.
2. **Realized paid-cohort contribution at 30/60/90 days.** Retain all initial independent payers in each cohort denominator, including cancellations. Reconcile net receipts, refunds, fees, actual supplier/usage/support and attributable trial-service costs; show total and per initial payer. Separate cash receipts from service-period revenue, especially annual plans; flag estimates/late invoices for true-up. Subtract acquisition and fixed overhead explicitly in separate views. Contribution is not profit. Drivers: actual cost per served user/Item, including unpaid users, and net receipts per initial payer.
3. **Second paid-cycle retention, monthly plans.** Denominator: all first-time monthly payers whose next renewal opportunity has matured, including cancellations before renewal. Numerator: successful second recurring charges, net of reversals known at the cutoff, with a documented refund-observation window. Separate voluntary cancellation from payment failure. Annual users require a separate service/coverage view; 90 days cannot establish annual renewal. Drivers: ongoing understandable monitoring value and avoidable access/payment failures.

Use stable pseudonymous IDs, UTC boundaries, release/cohort, and consent-permitted channel metadata. Exclude/report staff, tests, free entitlements, bots and duplicate accounts. Report immature cohorts and unknown costs, not invented zeros. Billing records/webhooks, not client button clicks, establish financial outcomes. No CAC, retention, revenue or conversion benchmark is assumed.

## 27.2 Two guardrail families

- **Truth and safety:** reviewed critical money/unsupported-cause errors; false positives and missed known bills with separate known-truth denominators; coverage/freshness failures; ownership/security incidents. Zero known critical errors is a release-blocking safety target, not proof of population-wide accuracy or security certification.
- **Customer burden and cost:** support minutes, complaint/refund reasons, broken disconnect/delete/cancel flows, and cost of nonpaying/dormant/errored connections. Set affordable support and acquisition limits from actual costs and cash capacity, not generic finance-app benchmarks.

Preserve unknowns, reviewer disagreement and data gaps. Financial documents, raw statement text, credentials, account numbers and transaction histories do not belong in general analytics events. Any minimal instrumentation must respect consent, access and retention policies.

## 27.3 Secondary diagnostics

Track discovery precision/recall, duplicate streams, statement-field accuracy, supported/unknown explanations, meaningful alert noise, reconnect success and time to first sync. Use corrections and loss reasons to diagnose the primary outcomes. Downloads, daily opens, registrations, raw alert counts and gross ARR scenarios do not prove useful retained paid monitoring.

---

# 28. Technical debt register

Track deliberately rather than fixing everything immediately.

Known categories:

- legacy `BILLWATCH_*` infrastructure identifiers;
- `/opt/billwatch`;
- legacy secure-storage keys;
- legacy Stripe metadata keys;
- legacy cookie/purpose identifiers;
- legacy BillBeacon compatibility domains/aliases;
- MAUI transitional code;
- startup EF migrations;
- historical branding in operational test domains/fixtures;
- stale branch refs until deleted.

These are not all safe search-and-replace tasks.

Each compatibility rename needs:

- migration plan;
- rollback plan;
- dual-read/dual-write where required;
- production coordination;
- tests.

---

# 29. Proposed legacy-identifier migration milestone

Priority: Later, after PWA/private-beta stability

Do not combine this with normal product work.

Potential migration groups:

1. customer-visible filenames/text;
2. internal DOM IDs;
3. test-only names;
4. environment variables;
5. cookie names;
6. Data Protection application/purpose names;
7. native secure-storage keys;
8. Stripe metadata keys;
9. production filesystem paths;
10. public domains.

Easy visible rename candidates can happen earlier only when compatibility is irrelevant.

Persistent identifiers require explicit migration.

---

# 30. Critical path from today

Planning baseline: 2026-10-18. Do not repeat already verified deployment #25 merely because older instructions below describe a failed deployment. A new release still needs the normal PR → development → promotion → exact-master checks → separately approved guarded deployment path.

1. **MV-01:** inspect Overview's recognized-total/coverage and no-history/zero-state behavior, then deliver the smallest independent correction with money/cadence/currency and mobile regressions. Do not duplicate #773–#776 or already integrated #767–#770.
2. **MV-02:** collect the remaining exact-release trust bundle, keeping #291 at 62/65 until operator-verifiable evidence closes its three remaining gates. Preserve real statements, database and both key rings; never substitute fixture restore or one-user smoke for clean-host/two-user proof.
3. **MV-03/04, safe parallel track:** founder-led opt-in interviews, securely consented truth cases and actual invoice/support-cost discovery. Initial planning windows are days 1–7 discovery and days 8–21 first-value review, not promised completion dates.
4. **MV-05:** after internal/trusted-beta and revenue gates, validate a clear paid offer with 5–10 independent customers. Suggested days 22–45 are conditional; no automatic billing/flag changes, annual-plan commitments or supplier purchases.
5. **MV-06:** as cohorts mature, review repeat value, second monthly payments, 30/60/90-day contribution and loss/support reasons. Suggested days 46–70 do not make immature cohorts mature.
6. **MV-07:** use days 71–90 as a possible bounded channel-learning window only if accuracy, retention, support and contribution justify growth. Establish an affordable acquisition budget from measured economics; spending/outreach need their own authority.
7. **Review the hypothesis:** if the customer wants a one-off review, bank-link trust blocks value, or the accepted price does not cover costs, change segment/scope/offer before adding broad features or buying traffic.

Stop scaling and repair critical monetary, ownership, security, recovery, billing-rights or data-loss failures. Publish only sanitized aggregate evidence; keep customer documents and case-level answers private. This roadmap revision does not complete any acceptance gate or grant launch approval.

<details>
<summary>Historical pre-2026-10-18 critical path — retained evidence, not the active queue</summary>

# 30. Critical path from today

The shortest credible path to production release is now **guarded deployment → same-release acceptance → external/device/governance closure**, not another feature sprint.

## ~~Step 1 — Complete the exact-head secret non-disclosure milestone~~

~~PR #649 exact head `1735c7512416a3fbf284ba2087f7ffb175a56961` passed FullWorth CI #1582 and Dependency Security #679, then merged to `development` as `998cd63c654be7a0fb012544865173a95e61e7e7`. PR #652 recorded the milestone after its own exact-head checks passed.~~

## Step 2 — Finish the evidence/governance remainder of #291

The ordinary repository-side security-hardening slices are complete through PR #662. Issue #291 is now **61/65 complete**.

The remaining four items require real evidence or repository-owner policy, not another generic application-code sprint:

- configure and prove immutable/off-host backup protection suitable for destructive-incident recovery;
- run a compromised-host/clean-host recovery exercise against the actual off-host recovery repository;
- decide whether `master`/`development` must require at least one independent approving review and apply that through an admin-capable GitHub path if required;
- preserve the rule that no production-security claim is valid without direct evidence from the exact deployed release.

Do not manufacture CI substitutes for provider-enforced immutability, clean-host recovery, or deployed-host evidence. Do not add unrelated security code merely to increase the checklist count.

## ~~Step 3 — Freeze the current release candidate~~

~~The security-hardened candidate `c092a9c76c5f4e811941400606c32d75a0a50a29` was superseded by deployment-path fixes discovered through guarded deploy attempts. PR #670 fixed runner-side release-SHA validation. PR #673 added secret-safe repair for identical duplicate runtime-database-password entries. PR #674 promoted the repaired candidate to `master` as `bc9c73954e3443f98ea56f003eac28df49122034`. AI-derived persistence remains disabled and deterministic extraction remains the production persistence authority.~~

## ~~Step 4 — Reconcile `development` and `master` deliberately~~

~~PR #675 synchronized the `bc9c7395...` master promotion ancestry back into `development` with zero source-file changes. Subsequent `development` changes are non-runtime repository maintenance only: release/handoff documentation plus CI change-detection/regression coverage. Application/runtime code remains aligned with the current master release tree. No force-push or destructive history rewrite was used.~~

## ~~Step 5 — Run exact-head release verification~~

~~PR #673 exact corrected head `f0ad457932b7b27599c840647f542b78d170685e` passed FullWorth CI #1618 and Dependency Security #713 before merge as `4d0385ec80242bc2b8839a9887d7841df1e28448`. PR #674 promoted that repair to exact master SHA `bc9c73954e3443f98ea56f003eac28df49122034`. Master-push FullWorth CI #1620 and Repository Governance #13 passed, and the exact attested production artifact is `fullworth-production-image-artifacts-bc9c73954e3443f98ea56f003eac28df49122034` (artifact ID `11292127567`, digest `sha256:d5ba31fb2d7222718bfd74c9518fcde5bbd45af59ca752a350f41db466bb2d1a`).~~

## Step 6 — Guarded-deploy the exact `master` release

**Current state:** Candidate `c8858a38b38d7eb0888d273b9a1a409308e565b4` is not deployed. The exact PR #711 head checks and current master CI, governance, CodeQL, and attested artifact passed; this is repository release evidence only.

Run #15 failed closed before candidate startup. Its report of a partially running public runtime conflicts with the later read-only inventory of OVH 40.160.137.55, which found zero Docker containers, zero Docker volumes, and a missing release marker.

Recovery and target identity remain unresolved: remote R2 access returned AccessDenied for the configured backup credential, and the copied objects have not passed encrypted Restic integrity or clean-host restore verification. Do not start public services against the empty inspected host or dispatch deployment until the guarded workflow target is reconciled and isolated recovery succeeds.

Do not assume the workflow and interactive SSH inspection reached the same machine or Compose project. Do not start the application against an empty database. The copied backup objects on this host have not passed encrypted Restic integrity or clean-host recovery verification.

**Recovery blocker:** Remote R2 recovery returned AccessDenied with the host's configured backup credential; a separate read-only recovery credential is required. PR #708 merged the verifier's passfile/secret wiring, and PR #709 added a production-host confirmation gate; neither supplies the R2 read credential or completes the R2 restore. Never expose the credential or broaden the production backup key to work around access denial.

**Next actions, in order:**

1. Through the approved secret-handling path, install the dedicated least-privilege R2 Object Read credential on the verified recovery host. Keep values out of chat, source control, shell history, and logs.
2. Re-run the isolated recovery drill against the remote encrypted repository. Require Restic integrity verification and restoration of the database, statements, and both Data Protection key rings; record sanitized evidence only.
3. In GitHub Environment `production`, make `FULLWORTH_PRODUCTION_SSH_HOST` an inspectable non-secret variable set to `40.160.137.55` only after verifying the pinned host-key entry belongs to that OVH server. The workflow now requires typing the same target into `confirm_production_host` and refuses a mismatch before artifact download or SSH. Verify Compose project, containers, volumes, and release marker read-only; do not restart or stop services based on the conflicting run report.
4. Preserve the existing live release and data. Do not deploy until the actual target is identified, recovery succeeds, the exact-master artifact remains valid, and every guarded preflight passes.
5. Only then use the guarded production workflow for the current exact `master` SHA. Require its automatic auth smoke, public API/Web readiness, and release marker to confirm the same deployed SHA.

No current live production release is established. CI, an attested image, a source checkout, or the same-host object copy does not prove deployment or recovery.
## Step 7 — Build one same-release private-beta evidence bundle

Against the exact deployed candidate, complete and correlate:

1. objective cross-user Web/BFF/API ownership proof with two controlled identities and controlled foreign-owned resources;
2. controlled Plaid connect/update/reconnect lifecycle plus Hosted Link human-return observation;
3. controlled representative PDF/scanned-PDF/JPG/PNG statement lifecycle;
4. semantic/OCR review against operator-known facts;
5. bill matching/change/explanation/alert outcome review;
6. disposable account-deletion proof;
7. controlled reboot proof;
8. independent external alert-receipt proof;
9. clean-host restore against the actual off-host encrypted repository;
10. provider-enforced immutable/WORM/Object-Lock-equivalent backup proof;
11. production release/integrity/containment evidence.

Do not mix evidence from unrelated deployed releases without an explicit documented relationship.

## Step 8 — Complete physical Android installed-PWA acceptance

Close issue #251 only after all required Android checks pass on the exact live release and the metadata-only acceptance record is created.

Browser/Chromium/emulator evidence is not a substitute.

Re-test iOS issue #258 separately on the then-current production release; do not make speculative manifest/service-worker changes if the failure no longer reproduces.

## Step 9 — Complete external provider/product acceptance

Where those capabilities are included in the release:

- prove Google/Apple external-auth callback, account creation/sign-in/linking and isolation behavior;
- complete real-world Plaid payroll/sandbox acceptance for Paycheck Bill Plan issue #293;
- verify provider failure/reconnect behavior;
- preserve only non-sensitive acceptance metadata.

## Step 10 — Make the AI release scope explicit

For the initial public release, choose one evidence-backed state:

- keep deterministic extraction as the production authority and explicitly leave AI-derived persistence disabled; or
- complete the local/open-weight runtime, held-out accuracy, unsupported-claim, fallback, resource/load, rollback and approval gates before activation.

Do not ship an ambiguous half-enabled AI persistence path.

## Step 11 — Complete governance and legal gates

Before commercial/public launch:

- add required CI/security checks to the active protected-branch ruleset for `master` and `development`;
- decide and enforce the independent-approval policy through an admin-capable path;
- complete qualified commercial license review;
- complete qualified review of the exact customer-facing Terms/Privacy version;
- resolve third-party/model/runtime notice obligations;
- preserve the approved legal text through the normal PR/CI path.

## Step 12 — Run Internal Beta 0

Use the same deployed release and real controlled bills.

Track:

- false positive/negative recurring detection;
- statement extraction errors;
- unsupported explanations;
- alert usefulness/noise;
- account/provider failures;
- recovery/support friction;
- user-visible uncertainty behavior.

Fix release-blocking defects before expanding the tester population.

## Step 13 — Enter trusted external beta

Only after the Internal Beta 0 trust metrics and remaining external gates are acceptable:

- invite a deliberately small cohort;
- keep support and incident paths ready;
- continue observing financial-data correctness, ownership, provider behavior, latency, and alert quality;
- avoid turning subscription enforcement on simply because Stripe checkout exists.

## Step 14 — Revenue and broader launch

Revenue enforcement and broader launch require:

- proven subscription lifecycle;
- approved legal/commercial posture;
- acceptable unit economics;
- stable provider/infrastructure costs;
- production/recovery maturity;
- trustworthy bill/statement/change intelligence;
- acceptable beta retention and support burden;
- no unresolved P0/P1 security or financial-correctness defect.

---


</details>

---

# 31. What should not happen next

Avoid these traps:

- building many new financial modules before recurring-bill accuracy is trustworthy;
- optimizing MAUI startup instead of completing PWA cutover;
- turning the service worker into an offline financial-data cache;
- enabling AI persistence because a demo looks impressive;
- enabling subscription enforcement before lifecycle proof;
- rewriting all legacy production identifiers at once;
- introducing microservices or distributed queues before load requires them;
- shipping “Upload statement” or “Cancel subscription” buttons that do not perform real actions;
- treating an updated `master` branch as proof production has been deployed;
- manufacturing acceptance evidence from synthetic IDs.

---

# 32. Roadmap maintenance rules

Update this roadmap when:

- a milestone is completed;
- product direction materially changes;
- MAUI is retired;
- production release architecture changes;
- billing enforcement is enabled;
- a major new financial domain becomes committed;
- a security boundary changes;
- an external acceptance gate is completed;
- a roadmap assumption proves wrong.

When updating:

- preserve historical milestone intent where useful;
- mark completed work instead of rewriting history;
- remove stale exact SHAs when they no longer help;
- keep the “current snapshot” current;
- avoid duplicating detailed production procedures already documented elsewhere.

This roadmap is a sequencing and decision document, not a substitute for tests, source code, production evidence, or security review.


---

## Backup migration runbook (Cloudflare R2 to a replacement VPS)

When moving hosts, treat backup migration as a copy-and-verify operation. Do not delete or repoint the existing R2 repository until the replacement host has been independently verified.

1. Create a short-lived Cloudflare R2 credential with **Object Read only** permission scoped only to the source bucket `billwatch-production-backups-01`. Never commit or paste the credential into chat, source control, shell history, or logs.
2. Copy the complete Restic-compatible object tree to a private destination on the replacement host, using a mounted destination path and a pinned transfer tool.
3. Compare the source object count and aggregate byte count with the destination. A matching object count/size proves a complete object copy, not that encrypted Restic contents are readable.
4. Run the repository's Restic integrity and restore verification with the separately escrowed `RESTIC_PASSWORD`; verify the database, statements, Data Protection keys, release relationship, and permissions before treating the migration as a recovery proof.
5. Keep the original R2 repository unchanged until the restore proof and a second independent recovery path are complete. Revoke the temporary migration credential after verification.

The 2026-10-05 host-migration checkpoint copied 426 objects from `billwatch-production-backups-01` to `/home/debian/fullworth-backup-r2-migration` on the replacement VPS, totaling 6,479,351 bytes at the destination. Object-level parity is recorded; encrypted repository integrity and clean-host restore remain open acceptance gates. This migration does not establish production security or hard CPU/RAM isolation.
