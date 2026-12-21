import {Card, CardContent, CardDescription, CardHeader, CardTitle} from "@/components/ui/card";
import AuctionForm from "@/features/listings/AuctionForm";

export default async function CreatePage() {
    return (
        <Card className='w-3/4 mx-auto'>
            <CardHeader>
                <CardTitle className='text-2xl font-semibold'>Sell your Car</CardTitle>
                <CardDescription> Fill out the following form to auction your car</CardDescription>
            </CardHeader>
            <CardContent>
                <AuctionForm/>
            </CardContent>
        </Card>
    );
}