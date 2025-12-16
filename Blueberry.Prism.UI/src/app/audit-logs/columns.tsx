"use client";

import type { AuditLog } from "@/types/audit-log-types";
import { ColumnDef } from "@tanstack/react-table";

export const columns: ColumnDef<AuditLog>[] = [
	{
		accessorKey: "userName",
		header: "User",
		cell: ({ row }) => row.getValue("userName") || "System",
	},
	{
		accessorKey: "targetType",
		header: "Object",
		cell: ({ row }) => row.getValue("targetType") || "-",
	},
	{
		accessorKey: "actionType",
		header: "Action",
	},
	{
		accessorKey: "timestamp",
		header: "Timestamp",
		cell: ({ row }) => {
			const timestamp = row.getValue("timestamp") as string;
			return new Date(timestamp).toLocaleString();
		},
	},
	{
		accessorKey: "actionLog",
		header: "Details",
		cell: ({ row }) => {
			const actionLog = row.getValue("actionLog");
			if (!actionLog) return "-";
			return (
				<pre className="overflow-x-auto">
					{JSON.stringify(actionLog, null, 2)}
				</pre>
			);
		},
	},
];
