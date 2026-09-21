package main.java.util;

import java.util.function.Supplier;

public class Timer {

    public record Result(Number result, long ms) {
        public String formattedResult() {
            if (result.doubleValue() == result.longValue()) {
                return String.valueOf(result.longValue());
            }

            return result.toString();
        }
    }

    public static Result time(Supplier<Number> action) {
        long start = System.nanoTime();

        Number result = action.get();

        long elapsed = System.nanoTime() - start;

        return new Result(result, elapsed / 1_000_000);
    }
}
