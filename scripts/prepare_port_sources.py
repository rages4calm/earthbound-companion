# SPDX-License-Identifier: GPL-3.0-or-later
"""Prepare an isolated, pinned native port and SDL source; no ROM required."""
import argparse
import hashlib
from pathlib import Path, PurePosixPath
import subprocess
import urllib.request
import zipfile

NATIVE_REVISION = '76eacab54b05766b82c98da9c55d94d1236ece03'
SDL_REVISION = '5d249570393f7a37e037abf22cd6012a4cc56a71'
SDL_SHA256 = '8f71d910b4fd8eb9b40e2f33752cf17d50070e87d2985c54c6cd3e1da4b35f32'
# rcheevos v12.5.0 (MIT): RetroAchievements client used by the desktop game.
RCHEEVOS_REVISION = '1433173220a7eaede6a9ed7a18e94117be1821e0'
RCHEEVOS_SHA256 = '044d51d6a206ebef00536b9cd31c9b90310d99fe0f760a5cbf250aff1c821312'

def run(*args):
    subprocess.run(args, check=True)

def prepare(repo, destination):
    if destination.exists():
        raise ValueError('Choose a new native-source directory. Existing checkouts are never reset.')
    run('git', 'clone', '--no-checkout', 'https://github.com/seanstaggsQU/earthboundRecompLinux2026.git', str(destination))
    run('git', '-C', str(destination), 'checkout', '--detach', NATIVE_REVISION)
    run('git', '-C', str(destination), 'submodule', 'update', '--init', 'src/vendor/tamp')
    for name in ('native-companion.patch', 'native-portable.patch', 'native-achievements.patch', 'native-dialogue-camera.patch', 'native-render-input.patch', 'native-tessie-save.patch', 'native-palette-banks.patch', 'native-cinematic-cleanup.patch', 'native-battle-render-lifecycle.patch', 'native-text-typing.patch', 'native-cinematic-option.patch', 'native-psi-label.patch','native-paula-receipt.patch', 'native-npc-overlap-recovery.patch', 'native-delivery-letterbox-cleanup.patch', 'native-butterfly-spawn.patch', 'native-carpainter-letterbox.patch', 'native-passenger-bus-selection.patch', 'native-psi-tony-naming.patch', 'native-delivery-item-registers.patch', 'native-chest-awards.patch', 'native-starman-sprite.patch', 'native-sword-of-kings-drop.patch', 'native-enemy-count-lifecycle.patch', 'native-menu-money-comfort-options.patch', 'native-threed-npc-restoration.patch', 'native-redux-key-award-recipient.patch', 'native-f1-handoff-msu-toggle.patch', 'native-retroachievements.patch', 'native-windowless-input-dialogue.patch', 'native-file-select-copy.patch', 'native-ebtools-utf8.patch', 'native-macos-highdpi.patch', 'native-redux-show-ticket.patch', 'native-upstream-safety-fixes.patch', 'native-for-sale-customer-text.patch', 'native-redux-stamina-option.patch', 'native-redux-update.patch', 'native-redux-safe-upgrade.patch','native-redux-letterbox-ruby.patch','native-credits-photographs.patch'):
        patch = str(repo / 'patches' / name)
        run('git', '-C', str(destination), 'apply', '--check', patch)
        run('git', '-C', str(destination), 'apply', patch)

def pinned_archive(destination, name, url, revision, checksum):
    folder = destination / (name + '-' + revision)
    if folder.exists():
        raise ValueError('Use an empty ' + name + ' destination; source integrity must not be inferred from an existing directory.')
    destination.mkdir(parents=True, exist_ok=True)
    archive = destination / (name + '-source.zip')
    urllib.request.urlretrieve(url + revision, archive)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != checksum:
        raise ValueError(name + ' archive checksum mismatch')
    return folder, archive

def sdl(destination):
    folder, archive = pinned_archive(destination, 'SDL', 'https://codeload.github.com/libsdl-org/SDL/zip/', SDL_REVISION, SDL_SHA256)
    with zipfile.ZipFile(archive) as zipped:
        for entry in zipped.infolist():
            p = PurePosixPath(entry.filename)
            if p.is_absolute() or '..' in p.parts or any(':' in v or '\\' in v for v in p.parts) or p.parts[0] != folder.name:
                raise ValueError('Unsafe SDL archive path')
        zipped.extractall(destination)
    return folder

def rcheevos(destination):
    folder, archive = pinned_archive(destination, 'rcheevos', 'https://codeload.github.com/RetroAchievements/rcheevos/zip/', RCHEEVOS_REVISION, RCHEEVOS_SHA256)
    with zipfile.ZipFile(archive) as zipped:
        for entry in zipped.infolist():
            p = PurePosixPath(entry.filename)
            if p.is_absolute() or '..' in p.parts or any(':' in v or '\\' in v for v in p.parts) or p.parts[0] != folder.name:
                raise ValueError('Unsafe rcheevos archive path')
        zipped.extractall(destination)
    return folder

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--native', type=Path)
    parser.add_argument('--sdl', type=Path)
    args = parser.parse_args()
    repo = Path(__file__).resolve().parents[1]
    if args.native: prepare(repo, args.native.resolve())
    if args.sdl:
        print(sdl(args.sdl.resolve()))
        print(rcheevos(args.sdl.resolve()))
