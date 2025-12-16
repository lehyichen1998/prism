import { getLiquiditySymbolMultipliers } from "@/actions/liquidity-actions";
import { parseJwt } from "@/lib/utils";
import { LiquiditySymbolMultiplierResponse } from "@/types/liquidity-types";
import { Filters } from "@/types/pagination";
import { getSession, Session } from "@auth0/nextjs-auth0";
import { LiquiditySymbolMultipliersTable } from "./LiquiditySymbolMultipliersTable";

const fetchLiquiditySymbolMultipliers = async (
	skip: number,
	take: number,
	filters?: Filters
): Promise<LiquiditySymbolMultiplierResponse> => {
	"use server";

	const response = await getLiquiditySymbolMultipliers(take, skip, filters);

	return response.data as LiquiditySymbolMultiplierResponse;
};

export default async function LiquiditySymbolMultipliers({
	searchParams,
}: {
	searchParams: {
		page?: string;
		pageSize?: string;
		[key: string]: string | undefined;
	};
}) {
	const { page, pageSize, ...filters } = searchParams;
	const { accessToken } = (await getSession()) as Session;

	const payload = parseJwt<{ permissions: string[] }>(accessToken!);

	const currentPage = Number(page ?? 1) - 1;
	const currentPageSize = Number(pageSize ?? 10);
	const skip = currentPage * currentPageSize;
	const take = currentPageSize;

	const liquiditySymbolMultiplierResponse =
		await fetchLiquiditySymbolMultipliers(skip, take, filters);

	return (
		<div className="flex flex-col gap-3">
			<LiquiditySymbolMultipliersTable
				liquiditySymbolMultiplierResponse={liquiditySymbolMultiplierResponse}
				defaultFilters={filters}
				canUpdate={payload.permissions.includes(
					"liquidities:symbolMultipliers:update"
				)}
				canCreate={payload.permissions.includes(
					"liquidities:symbolMappings:create"
				)}
			/>
		</div>
	);
}
