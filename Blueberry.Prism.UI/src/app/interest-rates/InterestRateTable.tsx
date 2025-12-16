"use client";

import { DataTable } from "@/components/ui/data-table";
import { columns } from "./columns";
import { InterestRateConfiguration } from "@/types/interest-rate-configuration";
import { useRouter, useSearchParams } from "next/navigation";
import { useEffect, useState, useTransition } from "react";

export const InterestRateTable = ({ 
  interestRates,
  pageSize,
  pageIndex
}: { 
  interestRates: InterestRateConfiguration[];
  pageSize: number;
  pageIndex: number;
}) => {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [isPending, startTransition] = useTransition();
  const [pagination, setPagination] = useState({
    pageIndex,
    pageSize,
  });

  const updateUrl = (newPagination: {
    pageIndex: number;
    pageSize: number;
  }) => {
    const params = new URLSearchParams(searchParams);
    params.set("page", (newPagination.pageIndex + 1).toString());
    params.set("pageSize", newPagination.pageSize.toString());

    startTransition(() => {
      router.push(`?${params.toString()}`);
    });
  };

  useEffect(() => {
    if (
      !searchParams.get("page") &&
      pagination.pageIndex === 0
    ) {
      return;
    }

    updateUrl(pagination);
  }, [pagination.pageIndex, pagination.pageSize, searchParams, router]);

  // Calculate paginated data
  const start = pagination.pageIndex * pagination.pageSize;
  const end = start + pagination.pageSize;
  const paginatedData = interestRates.slice(start, end);

  return (
    <DataTable
      columns={columns}
      data={paginatedData}
      pageSize={pagination.pageSize}
      pageIndex={pagination.pageIndex}
      totalRows={interestRates.length}
      onPaginationChange={setPagination}
    />
  );
}; 