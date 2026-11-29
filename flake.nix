{
  description = "Yesser Calculator dev shell";

  inputs.nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";

  outputs =
    { self, nixpkgs }:
    let
      systems = [
        "x86_64-linux"
        "aarch64-linux"
      ];
      forAllSystems = f: nixpkgs.lib.genAttrs systems (system: f nixpkgs.legacyPackages.${system});
    in
    {
      devShells = forAllSystems (pkgs: {
        default = pkgs.mkShell {
          packages = [ pkgs.dotnet-sdk_10 ];
          shellHook = ''
            export DOTNET_ROOT=${pkgs.dotnet-sdk_10}/share/dotnet
          '';

          LD_LIBRARY_PATH = pkgs.lib.makeLibraryPath (
            with pkgs;
            [
              fontconfig
              freetype
              zlib
              libx11
              libice
              libsm
              libxcursor
              libxrandr
              libxi
              libxext
              wayland
              libxkbcommon
              libglvnd
            ]
          );
        };
      });
    };
}
