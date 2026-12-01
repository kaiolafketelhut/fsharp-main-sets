// F# Main Sets Demonstration
module FSharpMainSets.Program

[<EntryPoint>]
let main argv =
    printfn "=== F# Main Sets Demonstration ==="

    // Define a main set and subsidiary sets
    let mainSet = Set.ofList [1; 2; 3; 4; 5; 10; 20]
    let subSet1 = Set.ofList [3; 4; 5]
    let subSet2 = Set.ofList [20; 30; 40]

    printfn "Main Set: %A" mainSet
    printfn "Subset 1: %A" subSet1
    printfn "Subset 2: %A" subSet2

    // Set Operations
    let unionResult = Set.union mainSet subSet2
    let intersectResult = Set.intersect mainSet subSet1
    let diffResult = Set.difference mainSet subSet1

    printfn "Union (Main + Subset2): %A" unionResult
    printfn "Intersection (Main & Subset1): %A" intersectResult
    printfn "Difference (Main - Subset1): %A" diffResult

    // Membership checks
    printfn "Main set contains 10? %b" (Set.contains 10 mainSet)
    printfn "Subset 1 is subset of Main set? %b" (Set.isSubset subSet1 mainSet)

    0
