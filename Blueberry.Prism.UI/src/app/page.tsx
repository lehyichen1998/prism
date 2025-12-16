export default async function Home() {
	return (
		<>
			<div className="flex items-center">
				<h1 className="text-lg font-semibold md:text-2xl">
					Welcome to PRISM!
				</h1>
			</div>
			<div className="flex flex-1 items-center justify-center rounded-lg border border-dashed shadow-sm">
				<div className="flex flex-col items-center gap-3 text-center">
					<h3 className="text-2xl font-bold tracking-tight">
						Please select a menu to get started.
					</h3>
					<p className="text-sm text-muted-foreground">
						Use the navigation menu to access:
					</p>
					<ul className="text-sm text-muted-foreground list-disc">
						<li>Swaps - Manage trading symbol swap settings</li>
						<li>Audit Logs - View system activity and changes</li>
					</ul>
				</div>
			</div>
		</>
	);
}
