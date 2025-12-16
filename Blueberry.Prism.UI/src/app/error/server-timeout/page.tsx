import ErrorComponent from "@/components/ErrorComponent";
import { ExceptionCode } from "@/types/enums/exceptionCode";

export default async function ServerTimeout({
	searchParams,
}: {
	searchParams: { redirectTo: string };
}) {
	const { redirectTo } = searchParams;
	return (
		<ErrorComponent message={ExceptionCode.ERROR_504} redirectTo={redirectTo} />
	);
}
