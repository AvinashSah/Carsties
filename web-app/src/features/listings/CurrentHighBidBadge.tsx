import {clsx} from "cn";
import {Badge} from "@/components/ui/badge";
import {inrFormatter} from "@/lib/utils";
import {useSignalR} from "@/contexts/SignalRContext";
import {useEffect, useState} from "react";
import {Bid} from "@/lib/types";

type Props = {
    amount?: number;
    reservePrice: number;
    auctionId: string;
}

export default function CurrentHighBidBadge({amount, reservePrice, auctionId}: Props) {
    const connection = useSignalR();
    const [currentAmount, setCurrentAmount] = useState(amount);

    useEffect(() => {
        if (!connection) return;

        const handleBidPlaced = (bid: Bid) => {
            if (bid.auctionId !== auctionId) return;
            if (!bid.bidStatus.includes('Accepted')) return;
            setCurrentAmount(Number(bid.amount));
        }

        connection.on('BidPlaced', handleBidPlaced);

        return () => {
            connection.off('Bidplaced', handleBidPlaced);
        }
    })

    const text = currentAmount ? `${inrFormatter.format(currentAmount)}` : 'No bids';

    return (
        <Badge className={clsx('border-2 border-white text-white py-1 px-2 rounded-lg', {
            'bg-green-600': amount && amount >= reservePrice,
            'bg-amber-600': amount && amount < reservePrice,
            'bg-red-600': !amount
        })}>
            {text}
        </Badge>
    );
}