package main.java.y2021;

import main.java.framework.Solver;
import main.java.util.Pair;

import java.util.List;

public class Day2 extends Solver<List<Pair<String, Integer>>> {

    /** Parse the input into a list of pairs (Instruction, amount). */
    @Override
    public List<Pair<String, Integer>> parse(List<String> input) {
        return input.stream()
                .map(s -> s.split(" "))
                .map(l -> new Pair<>(l[0], Integer.parseInt(l[1])))
                .toList();
    }

    /** Carry out each instruction, keeping track of depth and position. */
    @Override
    public Number part1(List<Pair<String, Integer>> data) {
        int depth = 0;
        int pos = 0;
        for (Pair<String, Integer> instr : data) {
            switch (instr.getLeft()) {
                case "forward" -> pos += instr.getRight();
                case "down" -> depth += instr.getRight();
                case "up" -> depth -= instr.getRight();
            }
        }
        return depth * pos;
    }

    /** Again, carry out each instruction, but this time with aim. */
    @Override
    public Number part2(List<Pair<String, Integer>> data) {
        int depth = 0;
        int pos = 0;
        int aim = 0;
        for (Pair<String, Integer> instr : data) {
            switch (instr.getLeft()) {
                case "forward" -> {
                    depth += aim * instr.getRight();
                    pos += instr.getRight();
                }
                case "down" -> aim += instr.getRight();
                case "up" -> aim -= instr.getRight();
            }
        }
        return depth * pos;
    }
}
