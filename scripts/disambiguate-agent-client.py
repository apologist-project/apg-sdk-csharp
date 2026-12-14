#!/usr/bin/env python3
"""Split the generated Agent sub-client off the root IAgentClient interface.

Fern names the root client and the Agent pause/resume client both
``IAgentClient`` in namespace ``Apologist``, and marks both partial. The C#
compiler merges them, so neither class can implement the result. This rewrites
the sub-client to ``IAgentOperationsClient`` and is safe to run more than once.
"""

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "src" / "Apologist"

REPLACEMENTS = (
    ("Agent/IAgentClient.cs", "interface IAgentClient", "interface IAgentOperationsClient"),
    ("Agent/AgentClient_.cs", "class AgentClient_ : IAgentClient", "class AgentClient_ : IAgentOperationsClient"),
    ("IAgentClient.cs", "IAgentClient Agent", "IAgentOperationsClient Agent"),
    ("AgentClient.cs", "IAgentClient Agent", "IAgentOperationsClient Agent"),
)


def main() -> None:
    for relative, old, new in REPLACEMENTS:
        path = ROOT / relative
        if not path.is_file():
            continue
        text = path.read_text(encoding="utf-8")
        if old not in text:
            continue
        path.write_text(text.replace(old, new), encoding="utf-8")


if __name__ == "__main__":
    main()
