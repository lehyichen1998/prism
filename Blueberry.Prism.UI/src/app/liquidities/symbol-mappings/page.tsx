import { getLiquiditySymbolMappings } from "@/actions/liquidity-actions";
import { parseJwt } from "@/lib/utils";
import { LiquiditySymbolMappingResponse } from "@/types/liquidity-types";
import { Filters } from "@/types/pagination";
import { getSession, Session } from "@auth0/nextjs-auth0";
import { LiquiditySymbolMappingsTable } from "./LiquiditySymbolMappingsTable";

const fetchLiquiditySymbolMappings = async (
	skip: number,
	take: number,
	filters?: Filters
): Promise<LiquiditySymbolMappingResponse> => {
	"use server";

	const response = await getLiquiditySymbolMappings(take, skip, filters);

	return response.data as LiquiditySymbolMappingResponse;
};

export default async function LiquiditySymbolMappings({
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

	const liquiditySymbolMappingResponse = await fetchLiquiditySymbolMappings(
		skip,
		take,
		filters
	);

	return (
		<div className="flex flex-col gap-3">
			<LiquiditySymbolMappingsTable
				liquiditySymbolMappingResponse={liquiditySymbolMappingResponse}
				defaultFilters={filters}
				canUpdate={payload.permissions.includes(
					"liquidities:symbolMappings:update"
				)}
				canCreate={payload.permissions.includes(
					"liquidities:symbolMappings:create"
				)}
			/>
		</div>
	);
}
