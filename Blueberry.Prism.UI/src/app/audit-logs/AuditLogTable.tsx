"use client";

import { getAuditLogs } from "@/actions/audit-log-actions";
import { SelectMenu } from "@/components/SelectMenu";
import { DataTable } from "@/components/ui/data-table";
import { Skeleton } from "@/components/ui/skeleton";
import { AuditLogResponse } from "@/types/audit-log-types";
import { Filters } from "@/types/pagination";
import { useEffect, useState, useTransition } from "react";
import { columns } from "./columns";

export const AuditLogTable = () => {
	const [isLoading, startTransition] = useTransition();
	const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 10 });
	const [data, setData] = useState<AuditLogResponse>({ data: [], total: 0 });
	const [filters, setFilters] = useState<Filters>({});

	useEffect(() => {
		const fetchData = async () => {
			const skip = pagination.pageIndex * pagination.pageSize;
			const response = await getAuditLogs(pagination.pageSize, skip, filters);
			if (response.success) {
				setData(response.data as AuditLogResponse);
			}
		};

		startTransition(() => fetchData());
	}, [pagination.pageIndex, pagination.pageSize, filters]);

	const handleFilterChange = (newFilters: Filters) => {
		setFilters(newFilters);
		setPagination({ pageIndex: 0, pageSize: 10 });
	};

	return (
		<div className="pl-1">
			<div className="w-full mb-3">
				<div className="grid grid-cols-3 gap-4">
					<SelectMenu
						name="targetTypes"
						items={[
							{ key: "All", value: "All" },
							{ key: "Swap", value: "Swap" },
							{ key: "Holiday", value: "Holiday" },
							{ key: "Session", value: "Session" },
							{ key: "TradingServer", value: "TradingServer" },
							{ key: "LiquiditySymbolMapping", value: "LiquiditySymbolMapping" },
						]}
						onChange={(value) => {
							handleFilterChange({ ...filters, targetTypes: value });
						}}
						defaultValue={filters.targetTypes ?? "All"}
					/>
				</div>
			</div>
			{!isLoading ? (
				<DataTable
					columns={columns}
					data={data.data}
					pageSize={pagination.pageSize}
					pageIndex={pagination.pageIndex}
					totalRows={data.total}
					onPaginationChange={setPagination}
				/>
			) : (
				<div className="flex items-center space-x-4">
					<Skeleton className="h-[80vh] w-full" />
				</div>
			)}
		</div>
	);
};
