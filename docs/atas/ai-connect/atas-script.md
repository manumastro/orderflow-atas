<!-- Fonte: risorsa atas://docs/atas-script del server MCP di ATAS X 8.0.16.678, letta il 12 novembre 2026. Testo di ATAS, non modificato. -->

# ATAS Script — guide for AI agents

ATAS Script is the language of Script Lab indicators in ATAS. It reads like TradingView Pine Script
(versions 4–6: `//@version=5`, `indicator(...)`, `plot(...)`, `ta.*`, `math.*`, `str.*`, `array.*`,
`map.*`, `matrix.*`, `color.*`, drawings, `type`/`method`/`enum`, `switch`, `for ... in`, tuples),
but it is compiled to C# inside ATAS and has its own rules. Do not assume a Pine feature exists:
check the reference below and let the compiler tell you.

## Workflow

1. Write the source and check it with `scripts_validate` (compiles without saving).
2. Fix every diagnostic: each has a code, a message and a line number.
3. Create the indicator with `scripts_create` (or update one with `scripts_update_source`).
4. Add it to a chart with `scripts_add_to_chart`; `scripts_open_in_editor` shows the code to the user.

Alternatively write a C# indicator (`kind: "CSharp"`): a class deriving from `ATAS.Indicators.Indicator`
with `OnCalculate(int bar, decimal value)`.

## Differences from Pine Script

- **Order flow is built in** (Pine has none): `bar.*` (delta, ask/bid volume, trades, POC, VAH/VAL,
  max/min delta, cumulative delta) and `footprint.*` (volume, ask, bid, delta and trades at a price,
  level count, buy/sell imbalances). Use them for footprint and delta logic.
- **No other timeframes or symbols**: `request.security` is an error (PINE010) unless the platform
  explicitly allows the downgrade; `request.financial` and similar are errors. Build logic on the
  chart's own series.
- **No strategies**: `strategy(...)` is rewritten to `indicator(...)` (PINE012) and order calls are
  dropped. ATAS Script indicators draw and alert; trading goes through the platform.
- **Unknown built-ins are errors** (PINE013) instead of silently returning `na`.
- **Named arguments of built-ins bind by name**; an unknown or duplicated name is an error (PINE014).
- `fill()` supports one colour per fill (no per-bar fill colours); `plot.style_linebr` and
  `plot.style_areabr` draw as regular lines and areas.
- `varip` keeps its value between ticks of the live bar, like Pine.

## Diagnostics

| Code | Meaning |
|---|---|
| PINE010 | Unsupported `request.*` / `strategy.*` feature |
| PINE011 | `request.security` downgraded to the chart timeframe (warning) |
| PINE012 | `strategy()` converted to `indicator()` |
| PINE013 | Unknown built-in function or member |
| PINE014 | Wrong named argument of a built-in function |

Other errors are C# compiler errors of the generated code; their line numbers point to the script.

## Built-in reference

### core

- `indicator(title, overlay=false, ...) -> void` — Declares script metadata and display options.
- `plot(series, title, color, style) -> plot` — Plots a numeric series.
- `plotshape(condition, title, shape, location, color) -> void` — Draws a marker when a condition is true.
- `plotchar(condition, title, char, location, color) -> void` — Draws text or a character marker when a condition is true.
- `plotarrow(series, title, colorup, colordown) -> void` — Draws up or down arrows from a signed numeric series.
- `plotcandle(open, high, low, close, title, color) -> void` — Colors or draws custom candles from OHLC values.
- `plotbar(open, high, low, close, title, color) -> void` — Draws custom bars from OHLC values.
- `hline(price, title, color, linestyle, linewidth) -> hline` — Draws a horizontal reference line.
- `fill(plot1, plot2, color) -> void` — Fills the range between two plots or values.
- `bgcolor(color) -> void` — Sets the chart background color for the current bar.
- `barcolor(color) -> void` — Sets the candle color for the current bar.
- `alert(message, freq) -> void` — Emits a script alert message.
- `alertcondition(condition, title, message) -> void` — Declares an alert condition.
- `max_bars_back(variable, num) -> void` — Provides a maximum history lookback hint.
- `na(value) -> bool` — Tests whether a value is not available.
- `nz(value, replacement=0) -> series` — Replaces an unavailable value with a fallback.
- `fixnan(source) -> series` — Carries the previous value through gaps.
- `iff(condition, then, else) -> series` — Returns one of two values based on a condition.
- `avg(value1, value2, ...) -> series` — Returns the average of the provided values.
- `timestamp(year, month, day, hour, minute, second) -> int` — Builds a Unix timestamp in milliseconds.
- `not(value) -> bool` — Negates a boolean expression.
- `bool(value) -> bool` — Converts a value to a boolean.
- `int(value) -> int` — Converts a value to an integer.
- `float(value) -> float` — Converts a value to a floating point number.
- `string(value) -> string` — Converts a value to a string.
- `line.new(x1, y1, x2, y2, ...) -> line` — Creates a line drawing object.
- `label.new(x, y, text, ...) -> label` — Creates a label drawing object.
- `box.new(left, top, right, bottom, ...) -> box` — Creates a box drawing object.
- `table.new(position, columns, rows, ...) -> table` — Creates a table drawing object.
- `linefill.new(line1, line2, color) -> linefill` — Creates a fill between two lines.
- `polyline.new(points, curved, closed, ...) -> polyline` — Creates a polyline drawing object.
- `close -> series` — Current bar close price.
- `open -> series` — Current bar open price.
- `high -> series` — Current bar high price.
- `low -> series` — Current bar low price.
- `volume -> series` — Current bar volume.
- `hl2 -> series` — Average of high and low.
- `hlc3 -> series` — Average of high, low, and close.
- `ohlc4 -> series` — Average of open, high, low, and close.
- `hlcc4 -> series` — Average of high, low, and two closes.
- `bar_index -> int` — Zero-based index of the current bar.
- `last_bar_index -> int` — Index of the last available bar.
- `last_bar_time -> int` — Time of the last available bar.
- `time -> int` — Opening time of the current bar.
- `time_close -> int` — Closing time of the current bar.
- `timenow -> int` — Current UTC time in milliseconds.
- `year -> int` — Year of the current bar time.
- `month -> int` — Month of the current bar time.
- `dayofmonth -> int` — Day of month of the current bar time.
- `dayofweek -> int` — Day of week of the current bar time.
- `hour -> int` — Hour of the current bar time.
- `minute -> int` — Minute of the current bar time.
- `second -> int` — Second of the current bar time.
- `size.auto -> size` — Automatic marker or label size.
- `size.tiny -> size` — Tiny marker or label size.
- `size.small -> size` — Small marker or label size.
- `size.normal -> size` — Normal marker or label size.
- `size.large -> size` — Large marker or label size.
- `size.huge -> size` — Huge marker or label size.
- `dayofweek.sunday -> int` — Sunday day-of-week constant.
- `dayofweek.monday -> int` — Monday day-of-week constant.
- `dayofweek.tuesday -> int` — Tuesday day-of-week constant.
- `dayofweek.wednesday -> int` — Wednesday day-of-week constant.
- `dayofweek.thursday -> int` — Thursday day-of-week constant.
- `dayofweek.friday -> int` — Friday day-of-week constant.
- `dayofweek.saturday -> int` — Saturday day-of-week constant.

### ta

- `ta.sma(source, length) -> series` — Simple moving average.
- `ta.ema(source, length) -> series` — Exponential moving average.
- `ta.rma(source, length) -> series` — Running moving average.
- `ta.wma(source, length) -> series` — Weighted moving average.
- `ta.hma(source, length) -> series` — Hull moving average.
- `ta.swma(source) -> series` — Symmetrically weighted moving average.
- `ta.vwma(source, length) -> series` — Volume weighted moving average.
- `ta.rsi(source, length) -> series` — Relative strength index.
- `ta.macd(source, fast, slow, signal) -> tuple` — Moving average convergence divergence values.
- `ta.bb(source, length, mult) -> tuple` — Bollinger Bands basis and bands.
- `ta.bbw(source, length, mult) -> series` — Bollinger Bands width.
- `ta.kc(source, length, mult, useTrueRange=true) -> tuple` — Keltner Channel basis and bands.
- `ta.kcw(source, length, mult, useTrueRange=true) -> series` — Keltner Channel width.
- `ta.atr(length) -> series` — Average true range.
- `ta.tr(handle_na=false) -> series` — True range.
- `ta.supertrend(factor, length) -> tuple` — Supertrend value and direction.
- `ta.cci(source, length) -> series` — Commodity channel index.
- `ta.mfi(source, length) -> series` — Money flow index.
- `ta.stoch(source, high, low, length, smoothK, smoothD) -> series|tuple` — Stochastic oscillator values.
- `ta.dmi(diLength, adxSmoothing) -> tuple` — Directional movement index values.
- `ta.sar(start, increment, max) -> series` — Parabolic SAR.
- `ta.tsi(source, shortLength, longLength) -> series` — True strength index.
- `ta.cmo(source, length) -> series` — Chande momentum oscillator.
- `ta.alma(source, length, offset, sigma) -> series` — Arnaud Legoux moving average.
- `ta.linreg(source, length, offset=0) -> series` — Linear regression value.
- `ta.dev(source, length) -> series` — Mean absolute deviation.
- `ta.stdev(source, length) -> series` — Standard deviation.
- `ta.variance(source, length) -> series` — Variance over a window.
- `ta.correlation(source1, source2, length) -> series` — Correlation over a window.
- `ta.cum(source) -> series` — Cumulative sum.
- `ta.sum(source, length) -> series` — Rolling sum.
- `ta.highest(source, length) -> series` — Highest value over a window.
- `ta.lowest(source, length) -> series` — Lowest value over a window.
- `ta.highestbars(source, length) -> int` — Offset to the highest value over a window.
- `ta.lowestbars(source, length) -> int` — Offset to the lowest value over a window.
- `ta.change(source, length=1) -> series` — Difference from a previous value.
- `ta.rising(source, length) -> bool` — Tests whether values are rising.
- `ta.falling(source, length) -> bool` — Tests whether values are falling.
- `ta.barssince(condition) -> int` — Bars since a condition was true.
- `ta.valuewhen(condition, source, occurrence=0) -> series` — Value from a prior condition occurrence.
- `ta.crossover(source1, source2) -> bool` — Tests whether one series crosses above another.
- `ta.crossunder(source1, source2) -> bool` — Tests whether one series crosses below another.
- `ta.cross(source1, source2) -> bool` — Tests whether two series cross.
- `ta.mom(source, length) -> series` — Momentum over a window.
- `ta.roc(source, length) -> series` — Rate of change over a window.
- `ta.percentrank(source, length) -> series` — Percent rank over a window.
- `ta.percentile_nearest_rank(source, length, percentage) -> series` — Nearest-rank percentile over a window.
- `ta.percentile_linear_interpolation(source, length, percentage) -> series` — Interpolated percentile over a window.
- `ta.median(source, length) -> series` — Median value over a window.
- `ta.pivothigh(source, leftBars, rightBars) -> series` — Detects a pivot high.
- `ta.pivotlow(source, leftBars, rightBars) -> series` — Detects a pivot low.
- `ta.wpr(length) -> series` — Williams percent range.
- `ta.vwap(source=hlc3) -> series` — Session volume weighted average price.
- `ta.obv -> series` — On-balance volume.
- `ta.pvt -> series` — Price volume trend.
- `ta.accdist -> series` — Accumulation distribution value.
- `ta.nvi -> series` — Negative volume index.
- `ta.pvi -> series` — Positive volume index.
- `ta.wad -> series` — Williams accumulation distribution.
- `ta.wvad -> series` — Williams variable accumulation distribution.
- `ta.iii -> series` — Intraday intensity index.
- `ta.cog(source, length) -> series` — Center of gravity oscillator.
- `ta.max(source) -> series` — All-time maximum for a series.
- `ta.min(source) -> series` — All-time minimum for a series.
- `ta.range(source, length) -> series` — Range between highest and lowest values.
- `ta.mode(source, length) -> series` — Mode value over a window.
- `ta.rci(source, length) -> series` — Rank correlation index.

### math

- `math.abs(value) -> series` — Absolute value.
- `math.max(value1, value2, ...) -> series` — Maximum value.
- `math.min(value1, value2, ...) -> series` — Minimum value.
- `math.round(value, precision) -> series` — Rounds a value.
- `math.ceil(value) -> series` — Rounds a value upward.
- `math.floor(value) -> series` — Rounds a value downward.
- `math.sqrt(value) -> series` — Square root.
- `math.pow(base, exponent) -> series` — Power function.
- `math.log(value) -> series` — Natural logarithm.
- `math.log10(value) -> series` — Base-10 logarithm.
- `math.exp(value) -> series` — Exponential function.
- `math.sign(value) -> int` — Sign of a value.
- `math.sin(value) -> series` — Sine of an angle in radians.
- `math.cos(value) -> series` — Cosine of an angle in radians.
- `math.tan(value) -> series` — Tangent of an angle in radians.
- `math.asin(value) -> series` — Inverse sine in radians.
- `math.acos(value) -> series` — Inverse cosine in radians.
- `math.atan(value) -> series` — Inverse tangent in radians.
- `math.atan2(y, x) -> series` — Angle from Cartesian coordinates.
- `math.todegrees(radians) -> series` — Converts radians to degrees.
- `math.toradians(degrees) -> series` — Converts degrees to radians.
- `math.avg(value1, value2, ...) -> series` — Average of values.
- `math.random(min, max, seed) -> series` — Pseudo-random value.
- `math.round_to_mintick(value) -> series` — Rounds a value to the instrument tick size.
- `math.sum(source, length) -> series` — Rolling sum.
- `math.pi -> float` — Pi constant.
- `math.e -> float` — Euler number constant.
- `math.phi -> float` — Golden ratio constant.
- `math.rphi -> float` — Inverse golden ratio constant.

### str

- `str.tostring(value, format) -> string` — Converts a value to text.
- `str.format(format, args...) -> string` — Formats text with arguments.
- `str.length(value) -> int` — Returns string length.
- `str.contains(source, needle) -> bool` — Tests whether text contains a substring.
- `str.replace(source, old, new) -> string` — Replaces matching text.
- `str.replace_all(source, old, new) -> string` — Replaces all matching text.
- `str.substring(source, start, length) -> string` — Extracts part of a string.
- `str.upper(source) -> string` — Converts text to uppercase.
- `str.lower(source) -> string` — Converts text to lowercase.
- `str.startswith(source, prefix) -> bool` — Tests whether text starts with a prefix.
- `str.endswith(source, suffix) -> bool` — Tests whether text ends with a suffix.
- `str.tonumber(source) -> series` — Parses text as a number.
- `str.trim(source) -> string` — Removes leading and trailing whitespace.
- `str.pos(source, needle) -> int` — Returns the index of a substring.
- `str.split(source, separator) -> array` — Splits text into an array.
- `str.match(source, pattern) -> string` — Returns the first regular expression match.
- `str.repeat(source, count) -> string` — Repeats text.
- `str.format_time(time, format, timezone) -> string` — Formats a timestamp as text.

### color

- `color.new(color, transparency) -> color` — Applies transparency to a color.
- `color.rgb(red, green, blue, transparency=0) -> color` — Builds a color from RGB components.
- `color.from_gradient(value, low, high, colorLow, colorHigh) -> color` — Interpolates between two colors.
- `color.r(color) -> int` — Returns the red color component.
- `color.g(color) -> int` — Returns the green color component.
- `color.b(color) -> int` — Returns the blue color component.
- `color.t(color) -> int` — Returns the transparency component.
- `color.red -> color` — Named red color.
- `color.green -> color` — Named green color.
- `color.blue -> color` — Named blue color.
- `color.yellow -> color` — Named yellow color.
- `color.orange -> color` — Named orange color.
- `color.purple -> color` — Named purple color.
- `color.white -> color` — Named white color.
- `color.black -> color` — Named black color.
- `color.gray -> color` — Named gray color.
- `color.aqua -> color` — Named aqua color.
- `color.teal -> color` — Named teal color.
- `color.lime -> color` — Named lime color.
- `color.fuchsia -> color` — Named fuchsia color.
- `color.navy -> color` — Named navy color.
- `color.maroon -> color` — Named maroon color.
- `color.olive -> color` — Named olive color.
- `color.silver -> color` — Named silver color.

### array

- `array.new_float(size=0, initial_value=na) -> array` — Creates a float array.
- `array.new_int(size=0, initial_value=0) -> array` — Creates an integer array.
- `array.new_bool(size=0, initial_value=false) -> array` — Creates a boolean array.
- `array.new_string(size=0, initial_value='') -> array` — Creates a string array.
- `array.new_color(size=0, initial_value=color) -> array` — Creates a color array.
- `array.new_line() -> array` — Creates a line array.
- `array.new_label() -> array` — Creates a label array.
- `array.new_box() -> array` — Creates a box array.
- `array.new_table() -> array` — Creates a table array.
- `array.new_chartpoint() -> array` — Creates a chart point array.
- `array.new_polyline() -> array` — Creates a polyline array.
- `array.push(array, value) -> void` — Adds a value to the end of an array.
- `array.pop(array) -> value` — Removes and returns the last array value.
- `array.shift(array) -> value` — Removes and returns the first array value.
- `array.unshift(array, value) -> void` — Adds a value to the start of an array.
- `array.get(array, index) -> value` — Returns an array value by index.
- `array.set(array, index, value) -> void` — Sets an array value by index.
- `array.size(array) -> int` — Returns the number of array elements.
- `array.sort(array, order) -> void` — Sorts an array.
- `array.sort_indices(array, order) -> array` — Returns sorted indices for an array.
- `array.max(array) -> value` — Returns the maximum array value.
- `array.min(array) -> value` — Returns the minimum array value.
- `array.avg(array) -> value` — Returns the average array value.
- `array.sum(array) -> value` — Returns the sum of array values.
- `array.range(array) -> value` — Returns max minus min for an array.
- `array.mode(array) -> value` — Returns the most frequent array value.
- `array.standardize(array) -> array` — Returns standardized array values.
- `array.abs(array) -> array` — Returns absolute values for a numeric array.
- `array.percentrank(array, index) -> float` — Returns percent rank for an array value.
- `array.percentile_nearest_rank(array, percentage) -> value` — Returns nearest-rank percentile.
- `array.percentile_linear_interpolation(array, percentage) -> value` — Returns interpolated percentile.
- `array.binary_search(array, value) -> int` — Searches a sorted array.
- `array.binary_search_leftmost(array, value) -> int` — Searches the leftmost matching array index.
- `array.binary_search_rightmost(array, value) -> int` — Searches the rightmost matching array index.
- `array.covariance(array1, array2, biased=true) -> float` — Returns covariance between arrays.
- `array.includes(array, value) -> bool` — Tests whether an array contains a value.
- `array.contains(array, value) -> bool` — Tests whether an array contains a value.
- `array.clear(array) -> void` — Removes all array elements.
- `array.remove(array, index) -> value` — Removes an array element by index.
- `array.from(values...) -> array` — Creates an array from values.
- `array.insert(array, index, value) -> void` — Inserts a value into an array.
- `array.copy(array) -> array` — Copies an array.
- `array.concat(array1, array2) -> array` — Appends one array to another.
- `array.slice(array, from, to) -> array` — Copies a range from an array.
- `array.fill(array, value, from, to) -> void` — Fills an array with a value.
- `array.reverse(array) -> void` — Reverses array order.
- `array.join(array, separator='') -> string` — Joins array values into text.
- `array.indexof(array, value) -> int` — Returns the first matching index.
- `array.lastindexof(array, value) -> int` — Returns the last matching index.
- `array.first(array) -> value` — Returns the first array value.
- `array.last(array) -> value` — Returns the last array value.
- `array.median(array) -> value` — Returns the median array value.
- `array.stdev(array, biased=true) -> float` — Returns standard deviation of array values.
- `array.variance(array, biased=true) -> float` — Returns variance of array values.
- `array.every(array) -> bool` — Tests whether all array values are truthy.
- `array.some(array) -> bool` — Tests whether any array value is truthy.

### matrix

- `matrix.new(rows, columns, initial_value=na) -> matrix` — Creates a matrix.
- `matrix.set(matrix, row, column, value) -> void` — Sets a matrix cell.
- `matrix.get(matrix, row, column) -> value` — Returns a matrix cell.
- `matrix.row(matrix, row) -> array` — Returns a matrix row.
- `matrix.col(matrix, column) -> array` — Returns a matrix column.
- `matrix.column(matrix, column) -> array` — Returns a matrix column.
- `matrix.rows(matrix) -> int` — Returns the row count.
- `matrix.columns(matrix) -> int` — Returns the column count.
- `matrix.elements_count(matrix) -> int` — Returns the number of matrix elements.
- `matrix.fill(matrix, value, fromRow, fromCol, toRow, toCol) -> void` — Fills matrix cells.
- `matrix.add_row(matrix, row, values) -> void` — Adds a row to a matrix.
- `matrix.add_col(matrix, column, values) -> void` — Adds a column to a matrix.
- `matrix.remove_row(matrix, row) -> void` — Removes a matrix row.
- `matrix.remove_col(matrix, column) -> void` — Removes a matrix column.
- `matrix.copy(matrix) -> matrix` — Copies a matrix.
- `matrix.submatrix(matrix, fromRow, toRow, fromCol, toCol) -> matrix` — Copies part of a matrix.
- `matrix.reshape(matrix, rows, columns) -> void` — Reshapes a matrix.
- `matrix.reverse(matrix) -> void` — Reverses matrix element order.
- `matrix.transpose(matrix) -> matrix` — Transposes a matrix.
- `matrix.concat(matrix1, matrix2) -> matrix` — Concatenates matrices.
- `matrix.swap_rows(matrix, row1, row2) -> void` — Swaps two matrix rows.
- `matrix.swap_columns(matrix, col1, col2) -> void` — Swaps two matrix columns.
- `matrix.sort(matrix, column, order) -> void` — Sorts matrix rows.
- `matrix.sum(matrix1, matrix2) -> matrix` — Adds matrices or scalars.
- `matrix.diff(matrix1, matrix2) -> matrix` — Subtracts matrices or scalars.
- `matrix.mult(matrix1, matrix2) -> matrix` — Multiplies matrices or scalars.
- `matrix.kron(matrix1, matrix2) -> matrix` — Computes the Kronecker product.
- `matrix.pow(matrix, power) -> matrix` — Raises a matrix to a power.
- `matrix.det(matrix) -> float` — Returns matrix determinant.
- `matrix.inv(matrix) -> matrix` — Returns matrix inverse.
- `matrix.pinv(matrix) -> matrix` — Returns matrix pseudo-inverse.
- `matrix.rank(matrix) -> int` — Returns matrix rank.
- `matrix.trace(matrix) -> float` — Returns matrix trace.
- `matrix.min(matrix) -> float` — Returns the minimum matrix value.
- `matrix.max(matrix) -> float` — Returns the maximum matrix value.
- `matrix.avg(matrix) -> float` — Returns the average matrix value.
- `matrix.median(matrix) -> float` — Returns the median matrix value.
- `matrix.mode(matrix) -> float` — Returns the mode matrix value.
- `matrix.is_square(matrix) -> bool` — Tests whether a matrix is square.
- `matrix.is_zero(matrix) -> bool` — Tests whether a matrix is all zeroes.
- `matrix.is_identity(matrix) -> bool` — Tests whether a matrix is an identity matrix.
- `matrix.is_diagonal(matrix) -> bool` — Tests whether a matrix is diagonal.
- `matrix.is_antidiagonal(matrix) -> bool` — Tests whether a matrix is anti-diagonal.
- `matrix.is_symmetric(matrix) -> bool` — Tests whether a matrix is symmetric.
- `matrix.is_antisymmetric(matrix) -> bool` — Tests whether a matrix is antisymmetric.
- `matrix.is_triangular(matrix) -> bool` — Tests whether a matrix is triangular.
- `matrix.is_stochastic(matrix) -> bool` — Tests whether a matrix is stochastic.
- `matrix.is_binary(matrix) -> bool` — Tests whether a matrix contains only binary values.

### map

- `map.new() -> map` — Creates a map.
- `map.put(map, key, value) -> void` — Stores a value by key.
- `map.get(map, key) -> value` — Returns a value by key.
- `map.remove(map, key) -> value` — Removes a value by key.
- `map.size(map) -> int` — Returns the number of map entries.
- `map.contains(map, key) -> bool` — Tests whether a map contains a key.
- `map.has(map, key) -> bool` — Tests whether a map contains a key.
- `map.clear(map) -> void` — Removes all map entries.
- `map.keys(map) -> array` — Returns map keys.
- `map.values(map) -> array` — Returns map values.
- `map.put_all(map, source) -> void` — Copies entries from another map.
- `map.copy(map) -> map` — Copies a map.

### input

- `input(defval, title, ...) -> input` — Creates an input inferred from its default value.
- `input.int(defval, title, minval, maxval, step) -> int` — Creates an integer input.
- `input.float(defval, title, minval, maxval, step) -> float` — Creates a floating point input.
- `input.bool(defval, title) -> bool` — Creates a boolean input.
- `input.string(defval, title, options) -> string` — Creates a string input.
- `input.color(defval, title) -> color` — Creates a color input.
- `input.source(defval, title) -> series` — Creates a source series input.
- `input.enum(defval, title, options) -> enum` — Creates an enum input.
- `input.session(defval, title) -> string` — Creates a trading session input.
- `input.timeframe(defval, title) -> string` — Creates a timeframe input.
- `input.symbol(defval, title) -> string` — Creates a symbol input.
- `input.text_area(defval, title) -> string` — Creates a multi-line text input.
- `input.price(defval, title) -> float` — Creates a price input.
- `input.time(defval, title) -> int` — Creates a time input.

### bar

- `bar.delta -> series` — Current bar ask minus bid volume.
- `bar.ask_volume -> series` — Current bar ask volume.
- `bar.bid_volume -> series` — Current bar bid volume.
- `bar.max_delta -> series` — Maximum delta inside the bar.
- `bar.min_delta -> series` — Minimum delta inside the bar.
- `bar.cum_delta -> series` — Session cumulative delta.
- `bar.trades -> series` — Current bar trade count.
- `bar.buy_trades -> series` — Current bar buy-side trade count approximation.
- `bar.sell_trades -> series` — Current bar sell-side trade count approximation.
- `bar.poc -> series` — Price of control for the bar.
- `bar.poc_volume -> series` — Volume at the price of control.
- `bar.vah -> series` — Value area high for the bar.
- `bar.val -> series` — Value area low for the bar.
- `bar.avg_trade_size -> series` — Average trade size in the bar.
- `bar.max_volume_price -> series` — Price with maximum volume in the bar.
- `bar.delta_percent -> series` — Delta as a percent of volume.

### footprint

- `footprint.volume_at(price) -> series` — Returns volume at a price level.
- `footprint.ask_at(price) -> series` — Returns ask volume at a price level.
- `footprint.bid_at(price) -> series` — Returns bid volume at a price level.
- `footprint.delta_at(price) -> series` — Returns delta at a price level.
- `footprint.trades_at(price) -> int` — Returns trades at a price level.
- `footprint.levels() -> array` — Returns footprint price levels.
- `footprint.levels_count() -> int` — Returns the number of footprint levels.
- `footprint.max_volume_level() -> level` — Returns the level with maximum volume.
- `footprint.max_delta_level() -> level` — Returns the level with maximum positive delta.
- `footprint.min_delta_level() -> level` — Returns the level with maximum negative delta.
- `footprint.has_level(price) -> bool` — Tests whether a price level exists.
- `footprint.imbalance_buy(ratio) -> array` — Returns buy imbalance price levels.
- `footprint.imbalance_sell(ratio) -> array` — Returns sell imbalance price levels.

### barstate

- `barstate.isfirst -> bool` — True on the first bar.
- `barstate.islast -> bool` — True on the last bar.
- `barstate.ishistory -> bool` — True for historical bars.
- `barstate.isrealtime -> bool` — True for realtime calculations.
- `barstate.isnew -> bool` — True when the bar changes.
- `barstate.isconfirmed -> bool` — True when the bar is confirmed.
- `barstate.islastconfirmedhistory -> bool` — True on the last confirmed historical bar.

### syminfo

- `syminfo.ticker -> string` — Current instrument ticker.
- `syminfo.tickerid -> string` — Current instrument exchange-qualified ticker.
- `syminfo.description -> string` — Instrument description when available.
- `syminfo.mintick -> float` — Minimum price tick.
- `syminfo.pointvalue -> float` — Instrument point value.
- `syminfo.currency -> string` — Instrument currency when available.
- `syminfo.type -> string` — Instrument type when available.
- `syminfo.timezone -> string` — Instrument timezone.

### timeframe

- `timeframe.period -> string` — Current chart timeframe.
- `timeframe.main_period -> string` — Main chart timeframe.
- `timeframe.multiplier -> int` — Numeric timeframe multiplier.
- `timeframe.isintraday -> bool` — True for intraday timeframes.
- `timeframe.isdaily -> bool` — True for daily timeframes.
- `timeframe.isweekly -> bool` — True for weekly timeframes.
- `timeframe.ismonthly -> bool` — True for monthly timeframes.
- `timeframe.isseconds -> bool` — True for seconds or tick timeframes.
- `timeframe.isminutes -> bool` — True for minute timeframes.
- `timeframe.isdwm -> bool` — True for daily, weekly, or monthly timeframes.
- `timeframe.isticks -> bool` — True for tick timeframes.
- `timeframe.in_seconds(timeframe='') -> float` — Converts a timeframe to seconds.
- `timeframe.from_seconds(seconds) -> string` — Converts seconds to a timeframe string.

### plot

- `plot.style_line -> plot_style` — Line plot style.
- `plot.style_linebr -> plot_style` — Line-with-breaks plot style.
- `plot.style_histogram -> plot_style` — Histogram plot style.
- `plot.style_columns -> plot_style` — Columns plot style.
- `plot.style_cross -> plot_style` — Cross marker plot style.
- `plot.style_circles -> plot_style` — Circle marker plot style.
- `plot.style_stepline -> plot_style` — Step line plot style.
- `plot.style_stepline_diamond -> plot_style` — Step line diamond plot style.
- `plot.style_area -> plot_style` — Area plot style.
- `plot.style_areabr -> plot_style` — Area-with-breaks plot style.

### shape

- `shape.triangleup -> shape` — Triangle-up marker shape.
- `shape.triangledown -> shape` — Triangle-down marker shape.
- `shape.circle -> shape` — Circle marker shape.
- `shape.cross -> shape` — Cross marker shape.
- `shape.xcross -> shape` — X-cross marker shape.
- `shape.diamond -> shape` — Diamond marker shape.
- `shape.square -> shape` — Square marker shape.
- `shape.arrowup -> shape` — Arrow-up marker shape.
- `shape.arrowdown -> shape` — Arrow-down marker shape.
- `shape.flag -> shape` — Flag marker shape.
- `shape.labelup -> shape` — Label-up marker shape.
- `shape.labeldown -> shape` — Label-down marker shape.

### location

- `location.abovebar -> location` — Places a marker above the bar.
- `location.belowbar -> location` — Places a marker below the bar.
- `location.top -> location` — Places a marker at the top of the pane.
- `location.bottom -> location` — Places a marker at the bottom of the pane.
- `location.absolute -> location` — Uses the series value as marker price.

