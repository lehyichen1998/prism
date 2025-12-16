export default async function Layout({
	children,
	aBookMonitor,
	metrics,
}: Readonly<{
	children: React.ReactNode;
	aBookMonitor: React.ReactNode;
	metrics: React.ReactNode;
}>) {
	return (
		<div className="grid gap-8">
			{children}
			{metrics}
			{aBookMonitor}
		</div>
	);
}
