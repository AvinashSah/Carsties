
import {Auction, Bid} from "@/lib/types";
import {getCurrentUser} from "@/lib/auth";
import BidPanelContent from "@/features/listings/details/BidPanelContent";

type Props = {
    bids: Bid[]
    auction: Auction
}

export default async function BidPanel({bids, auction}: Props) {
    const user = await getCurrentUser();
    const isSeller = user?.username === auction.seller;


    const highBid = bids.reduce((prev, current) => {
        return Math.max(prev, Number(current.amount));
    }, 0);
    const isSold = auction.currentHighBid > 0 && auction.currentHighBid >= auction.reservePrice;

    return (
        <BidPanelContent
            bids={bids}
            auction={auction}
            isSeller={isSeller}
            initialHighBid={highBid}
            isSold={isSold}
            isLoggedIn={!!user}/>
    );
}