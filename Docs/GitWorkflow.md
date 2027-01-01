# Working with Git

Back to the [main file](../CLAUDE.md). The goal: working branches never break, and the history shows what changed, when and why.

## Main branches

| Branch | Purpose |
|---|---|
| `dev` | All development: code, mechanics, documents. Mark tests the game here |
| `main` | The main version of the game in the future. We do not touch it for now |

- **Nothing is merged or committed to `main`** until Mark directly asks for it. Only `dev` goes there, when Mark decides that the version is ready.
- Changes reach `dev` through a pull request, never as a direct commit.
- GitHub suggests `main` as the target by default, so check in every pull request that `dev` is selected.

## Working branches

- **Every mechanic has its own branch** and its own pull request. Do not mix two mechanics in one branch.
- Create a branch from a fresh `dev`. Its pull request also goes into `dev`.
- Split a large mechanic into several smaller branches, each of which leaves the game working.
- If one mechanic needs another, merge the one it depends on first.
- Delete the branch after the merge. Create a new one for follow-up work.

| What we do | Branch name | Example |
|---|---|---|
| Mechanic | `feature/<name>` | `feature/player-movement` |
| Bug fix | `fix/<name>` | `fix/double-jump` |
| A plugin or package on its own | `package/<name>` | `package/cinemachine` |
| Refactoring without a behaviour change | `refactor/<name>` | `refactor/health-events` |
| Documents | `docs/<name>` | `docs/enemy-design` |
| Project settings | `chore/<name>` | `chore/git-lfs` |

Names are in English, lowercase, with hyphens.

If the environment assigns a branch name to Claude and does not allow another one, work in the assigned branch, but the rule stays: one branch, one mechanic.

## Commits

- **One commit holds one complete thought.** If the description needs an "and", it is probably two commits.
- The project must compile after every commit.
- Commit refactoring and new behaviour separately.
- Review `git diff --staged` before a commit: no accidental scene changes, temporary files or secrets.
- An asset, script or folder is committed together with its `.meta`.

Format: English, a verb in the imperative mood, up to 72 characters, no full stop. If the reason is not obvious, explain it in the commit body.

```text
Add player ground movement
Fix jump triggering twice on landing
Add Cinemachine 3.1.4 package
```

Bad: `update`, `fix`, `changes`, `Add movement and inventory`.

## Plugins and packages

- **Every plugin is added in a separate commit**, without any game code in it.
- If a single mechanic needs it, the commit goes into that mechanic's branch, before the code that uses it. If the whole project needs it, create a separate `package/...` branch.
- The message states the name and the version, and the body says why it is needed.
- For Unity packages, commit `Packages/manifest.json` and `Packages/packages-lock.json` together.
- Updating and removing a plugin are also separate commits.
- The repository is public, so check the licence before adding anything. Do not commit paid Asset Store assets.

## Pull request

1. The branch is pushed, the changes match one task, the target branch is `dev`.
2. The description, in English, says what changed, how to check it in the game and what was not checked.
3. The checklist in [UnityGuide.md](UnityGuide.md) is done, and the mechanic's documents are updated.
4. Mark merges it, or Claude at Mark's direct request.
5. Use **Create a merge commit**, not a squash, so that the individual commits stay in the history.

## Scenes and prefabs

- Do not change one scene in two branches at the same time: such conflicts are hard to resolve.
- Build a mechanic in its own prefab and add the finished prefab to the scene.
- Resolve a conflict in a scene or a prefab with Smart Merge (UnityYAMLMerge) and check it in the editor.

## What we do not do

- Do not rewrite the history of `main`, `dev` or other people's branches, and do not `push --force` to them.
- Do not commit broken code to "fix it later".
- Do not commit `Library`, `Temp`, `Logs`, `UserSettings`, builds, keys or passwords.
- Fix a mistake in `main` or `dev` with a new commit or `git revert`.
