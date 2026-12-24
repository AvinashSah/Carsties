import {Suspense} from "react";
import {getListingDetails} from "@/features/listings/actions";
import {getCurrentUser} from "@/lib/auth";
import {notFound, redirect} from "next/navigation";
import {Card, CardContent, CardDescription, CardHeader, CardTitle} from "@/components/ui/card";
import {Separator} from "@/components/ui/separator";
import AuctionForm from "@/features/listings/AuctionForm";

export default function EditPage({params}: PageProps<"/listings/[id]/edit">) {
    return (
        <Suspense fallback={<p className='text-muted-foreground'>Loading listing...</p>}>
            <EditListing params={params}/>
        </Suspense>
    );
}

async function EditListing({params}: Pick<PageProps<"/listings/[id]/edit">, 'params'>) {
    const {id} = await params;
    const result = await getListingDetails(id);
    const user = await getCurrentUser();

    if (!result.ok && result.status === 404) notFound();
    if (!result.ok) throw new Error(result.error);

    if (result.ok && result.data.seller !== user?.username)
        return redirect(`/listings/${id}`);

    return (
        <Card className='w-3/4 mx-auto'>
            <CardHeader>
                <CardTitle className='text-2xl font-semibold'>Update your listing</CardTitle>
                <CardDescription>Whilst there are no bids you can edit your listing</CardDescription>
            </CardHeader>
            <Separator />
            <CardContent>
                <AuctionForm auction={result.data} />
            </CardContent>
        </Card>
    );
}