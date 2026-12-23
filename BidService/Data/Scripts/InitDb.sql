CREATE TABLE IF NOT EXISTS auctions
(
    id text PRIMARY KEY,
    auctionend timestamp without time zone NOT NULL,
    seller text NOT NULL,
    reserveprice integer NOT NULL,
    finished boolean NOT NULL default false
);

CREATE TABLE IF NOT EXISTS bids
(
    id text primary key,
    auctionid text not null,
    amount integer not null,
    bidder text not null,
    bidtime timestamp not null,
    bidstatus integer not null
);

CREATE INDEX IF NOT EXISTS ix_bids_auctionid on bids (auctionid);