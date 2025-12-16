import ErrorComponent from "@/components/ErrorComponent";
import { ExceptionCode } from "@/types/enums/exceptionCode";

export default async function Unauthorized({
	searchParams,
}: {
	searchParams: { redirectTo: string };
}) {
	const { redirectTo } = searchParams;
	return (
		<ErrorComponent message={ExceptionCode.ERROR_403} redirectTo={redirectTo} />
	);
}
