import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { EodReportComponent } from "./EodReportComponent";

export default async function Page() {
	return (
		<Card>
			<CardHeader>
				<CardTitle>EOD Report</CardTitle>
			</CardHeader>
			<CardContent>
				<EodReportComponent />
			</CardContent>
		</Card>
	);
}
