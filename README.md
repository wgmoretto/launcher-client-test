# Client de teste do launcher

Arquivos inteiramente fictícios para testar instalação e reparo pelo GitHub.

- client/Main.exe: demonstração Windows compilada do Main.cs (.NET Framework 4.x).
- client/Data/: dados de exemplo.
- manifest.json: versão, tamanho, SHA-256 e URL de cada arquivo.

O manifesto aponta para um commit imutável de arquivos. Para publicar uma atualização, altere os dados, faça commit/push, gere o manifesto usando o novo SHA no endereço raw.githubusercontent.com e publique o manifesto por último.

Este repositório não contém o client real de um jogo.
