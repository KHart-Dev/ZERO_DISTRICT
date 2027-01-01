# ZERO_DISTRICT

## 開発環境

NexusEngine Launcher で `ZERO_DISTRICT.nxproject` が指定するバージョンの Release をインストールし、プロジェクトを開いてエディタをビルドしてください。C# SDK (`SDK/Managed`) と `Nexus.CSharp.code-workspace` はビルド時に生成されます。C# を編集するときは生成されたワークスペースを VS Code で開いてください。

アセット本体、`.nxmeta`、`.nexusassets.json`、レベル、ソースコード、共有設定を Git で管理します。ビルド成果物、ローカルの SDK・ワークスペース、ロックファイル、削除済みアセットの退避フォルダー (`.nexus-trash`) は `.gitignore` の対象です。
