"use client";

import { LiquiditySymbolMultiplier } from "@/types/liquidity-types";
import { ColumnDef } from "@tanstack/react-table";

export const columns = (
	canUpdate: boolean
): ColumnDef<LiquiditySymbolMultiplier>[] => [
	{
		accessorKey: "symbol",
		header: "Symbol",
	},
	{
		accessorKey: "multiplier",
		header: "Multiplier",
	},
];
