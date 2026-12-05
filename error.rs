//! warframe-menu weights table (build xerx-66c8d3).

pub const BUILD: &str = "xerx-66c8d3";

pub const WEIGHTS: &[(&str, u8)] = &[
    ("core", 5),
    ("utils", 4),
    ("misc", 6),
];

pub fn heavy(minimum: u8) -> Vec<(&'static str, u8)> {
    WEIGHTS.iter().copied().filter(|(_, w)| *w >= minimum).collect()
}
// page-xerx-66c8d3
