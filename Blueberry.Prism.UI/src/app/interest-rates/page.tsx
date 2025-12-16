import { getInterestRates } from "@/actions/interest-rate-actions";
import { InterestRateTable } from "./InterestRateTable";
import { Button } from "@/components/ui/button";
import { ClockIcon } from "@heroicons/react/24/outline";
import Link from "next/link";
import { AddInterestRateModal } from "./AddInterestRateModal";

const fetchInterestRates = async (historical: boolean) => {
  "use server";
  
  const response = await getInterestRates(historical);
  return response.data;
};

export default async function InterestRatesPage({ 
  searchParams 
}: { 
  searchParams: { 
    page?: string;
    pageSize?: string;
    historical?: string;
  } 
}) {
  const page = Number(searchParams.page ?? 1);
  const pageSize = Number(searchParams.pageSize ?? 20);
  const historical = searchParams.historical === "true";

  const interestRates = await fetchInterestRates(historical);

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Interest Rate Management</h1>
        <div className="flex gap-2">
          <AddInterestRateModal />
          <Link href={`/interest-rates?historical=${!historical}&page=1`}>
            <Button variant="secondary">
              <ClockIcon className="h-4 w-4 mr-2" />
              See all {historical ? "current" : "historical"} rates
            </Button>
          </Link>
        </div>
      </div>
      <InterestRateTable 
        interestRates={interestRates}
        pageSize={pageSize}
        pageIndex={page - 1}
      />
    </div>
  );
}
