using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PermutationCombinationCalculator
{
    /// <summary>
    /// Query options for the Permutation & Combination Calculator API
    /// </summary>
    public class PermutationCombinationCalculatorQueryOptions
    {
        /// <summary>
        /// Total number of items, up to 1,000,000
        /// </summary>
        [JsonProperty("n")]
        public int N { get; set; }

        /// <summary>
        /// Number of items to choose (must be <= n), up to 1,000
        /// </summary>
        [JsonProperty("r")]
        public int R { get; set; }
    }
}
