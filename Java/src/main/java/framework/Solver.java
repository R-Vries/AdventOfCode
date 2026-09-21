package main.java.framework;

import java.util.List;

public abstract class Solver<T> {

    public abstract T parse(List<String> input);

    public abstract Number part1(T data) throws UnsupportedOperationException;

    public abstract Number part2(T data) throws UnsupportedOperationException;

    public Number solvePart1(List<String> input) throws UnsupportedOperationException {
        return part1(parse(input));
    }

    public Number solvePart2(List<String> input) throws UnsupportedOperationException {
        return part2(parse(input));
    }
}
