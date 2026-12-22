import {PageProps} from "next/dist/lib/metadata/metadata-resolution-primitives";
import {getListingDetails} from "@/features/listings/actions";
import {getCurrentUser} from "@/lib/auth";
import {notFound, redirect} from "next/navigation";
import {Card, CardContent, CardDescription, CardHeader, CardTitle} from "@/components/ui/card";
import AuctionForm from "@/features/listings/AuctionForm";

export default async function EditPage(props: PageProps<"/listings/[id]/edit">) {
    const {id} = await props.params;
    const result = await getListingDetails(id);
    const user = await getCurrentUser();

    if (!result.ok) {
        if (result.status === 404) notFound();
        throw new Error(result.error);
    }

    if (result.ok && result.data.seller !== user?.username) {
        return redirect(`/listings/${id}`)
    }

    return (
        <Card className='w-3/4 mx-auto'>
            <CardHeader>
                <CardTitle className='text-2xl font-semibold'>Update your listing</CardTitle>
                <CardDescription> Fill out the following form to update listing</CardDescription>
            </CardHeader>
            <CardContent>
                <AuctionForm auction={result.data}/>
            </CardContent>
        </Card>
    );
}