package main.java.y2021;

import main.java.framework.Solver;

import java.util.List;

public class Day1 extends Solver<List<Integer>> {

    /** Parse the input into a list of integers. */
    @Override
    public List<Integer> parse(List<String> input) {
        return input.stream()
                .map(Integer::parseInt)
                .toList();
    }

    /**
     * Simply keep count of how many increases in depth we have.
     */
    @Override
    public Number part1(List<Integer> data) {
        double result = 0;
        for (int i = 0; i < data.size() - 1; i++) {
            if (data.get(i) < data.get(i + 1)) {
                result++;
            }
        }
        return result;
    }

    /**
     * a + b + c < b + c + d is equal to a < d
     */
    @Override
    public Number part2(List<Integer> data) {
        double result = 0;
        for (int i = 0; i < data.size() - 3; i++) {
            if (data.get(i) < data.get(i + 3)) {
                result++;
            }
        }
        return result;
    }
}


