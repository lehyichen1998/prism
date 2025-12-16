"use client";

import { Badge } from "@/components/ui/badge";
import { LiquiditySymbolMapping } from "@/types/liquidity-types";
import { ColumnDef } from "@tanstack/react-table";
import { EditLiquiditySymbolMappingActions } from "./EditLiquiditySymbolMappingModal";

export const columns = (
	canUpdate: boolean
): ColumnDef<LiquiditySymbolMapping>[] => [
	{
		accessorKey: "provider",
		header: "Provider",
	},
	{
		accessorKey: "symbol",
		header: "Internal Symbol",
	},
	{
		accessorKey: "providerSymbol",
		header: "Provider Symbol",
	},
	{
		id: "alertsEnabled",
		header: "Alerts",
		cell: ({ row }: { row: { original: LiquiditySymbolMapping } }) => {
			return (
				<Badge variant={row.original.alertsEnabled ? "default" : "secondary"}>
					{row.original.alertsEnabled ? "Enabled" : "Disabled"}
				</Badge>
			);
		},
	},
	...(canUpdate
		? [
				{
					id: "actions",
					cell: ({ row }: { row: { original: LiquiditySymbolMapping } }) => {
						return (
							<EditLiquiditySymbolMappingActions
								liquiditySymbolMapping={row.original}
							/>
						);
					},
				},
		  ]
		: []),
];
