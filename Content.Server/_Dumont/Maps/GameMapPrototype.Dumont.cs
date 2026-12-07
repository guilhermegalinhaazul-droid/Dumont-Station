// SPDX-FileCopyrightText: 2026 Dumont Station contributors
// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Server.Maps;

public sealed partial class GameMapPrototype
{
    /// <summary>
    /// If true, role timers are disabled while this map is the active station map.
    /// Used by the Dev map so anyone can pick any job while testing.
    /// </summary>
    [DataField]
    public bool IgnoreRoleTimers;
}
