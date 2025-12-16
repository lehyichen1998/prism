"use client";

import { deleteInterestRateConfiguration } from "@/actions/interest-rate-actions";
import { Button } from "@/components/ui/button";
import { InterestRateConfiguration } from "@/types/interest-rate-configuration";
import { TrashIcon } from "@heroicons/react/20/solid";
import { ColumnDef } from "@tanstack/react-table";
import { format } from "date-fns";

export const columns: ColumnDef<InterestRateConfiguration>[] = [
  {
    accessorKey: "spreadGroup",
    header: "Spread Group",
  },
  {
    accessorKey: "annualInterestRate",
    header: "Annual Interest Rate",
    cell: ({ row }) => {
      const rate = row.getValue<number>("annualInterestRate");
      return `${rate.toFixed(2)}%`;
    },
  },
  {
    accessorKey: "effectiveFrom",
    header: "Effective Date",
    cell: ({ row }) => {
      const date = row.getValue<string>("effectiveFrom");
      return format(new Date(date), "dd/MM/yyyy");
    },
  },
  {
    accessorKey: "effectiveUntil",
    header: "Effective Until",
    cell: ({ row }) => {
      const date = row.getValue<string>("effectiveUntil");
      if (!date) return "";
      return format(new Date(date), "dd/MM/yyyy");
    },
  },
  {
    header: "Actions",
    cell: ({ row }) => {
      const handleDelete = async () => {
        await deleteInterestRateConfiguration(row.original.id);
      };
      return (
        <span>
          {!row.getValue("effectiveUntil") && (
            <Button
              onClick={handleDelete}
              variant="ghost"
              className="h-8 w-8 p-0"
            >
              <TrashIcon className="text-red-500 h-4 w-4" />
            </Button>
          )}
        </span>
      );
    },
  },
];
