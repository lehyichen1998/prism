"use client";

import { DataTable } from "@/components/ui/data-table";
import { Skeleton } from "@/components/ui/skeleton";
import { LiquiditySymbolMultiplierResponse } from "@/types/liquidity-types";
import { Filters } from "@/types/pagination";
import { useRouter, useSearchParams } from "next/navigation";
import { useEffect, useState, useTransition } from "react";
import { columns } from "./columns";
import { LiquiditySymbolMultipliersFilters } from "./LiquiditySymbolMappingsFilters";

export const LiquiditySymbolMultipliersTable = ({
	liquiditySymbolMultiplierResponse,
	canUpdate,
	canCreate,
	defaultFilters,
}: {
	liquiditySymbolMultiplierResponse: LiquiditySymbolMultiplierResponse;
	canUpdate: boolean;
	canCreate: boolean;
	defaultFilters?: {
		[key: string]: string | undefined;
	};
}) => {
	const router = useRouter();
	const searchParams = useSearchParams();
	const [isPending, startTransition] = useTransition();
	const [pagination, setPagination] = useState({
		pageIndex: Number(searchParams.get("page") ?? 1) - 1,
		pageSize: Number(searchParams.get("pageSize")) || 10,
	});
	const [filters, setFilters] = useState<Filters>(defaultFilters ?? {});

	const updateUrl = (newPagination: {
		pageIndex: number;
		pageSize: number;
	}) => {
		const params = new URLSearchParams(searchParams);
		params.set("page", (newPagination.pageIndex + 1).toString());
		params.set("pageSize", newPagination.pageSize.toString());

		Object.entries(filters).forEach(([key, value]) => {
			if (value !== undefined && value !== null) {
				params.set(key, value.toString());
			}
		});

		startTransition(() => {
			router.push(`?${params.toString()}`);
		});
	};

	useEffect(() => {
		if (
			!searchParams.get("page") &&
			pagination.pageIndex == 0 &&
			Object.keys(filters).length === 0
		) {
			return;
		}

		updateUrl(pagination);
	}, [pagination.pageIndex, pagination.pageSize, filters]);

	const handleFilterChange = (newFilters: Filters) => {
		setFilters(newFilters);
		setPagination({ pageIndex: 0, pageSize: 10 });
	};

	return (
		<>
			<LiquiditySymbolMultipliersFilters
				filters={filters}
				handleFilterChange={handleFilterChange}
				canCreate={canCreate}
				isPending={isPending}
			/>
			{isPending ? (
				<div className="flex flex-1">
					<Skeleton className="h-[60vh] w-full" />
				</div>
			) : (
				<DataTable
					columns={columns(canUpdate)}
					data={liquiditySymbolMultiplierResponse.data}
					pageSize={pagination.pageSize}
					pageIndex={pagination.pageIndex}
					totalRows={liquiditySymbolMultiplierResponse.total}
					onPaginationChange={setPagination}
				/>
			)}
		</>
	);
};
