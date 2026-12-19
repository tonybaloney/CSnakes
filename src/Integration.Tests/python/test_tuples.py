from typing import Annotated


def tuple_1(a: tuple[str]) -> tuple[str]:
    return a


def tuple_2(a: tuple[str, str]) -> tuple[str, str]:
    return a


def tuple_3(a: tuple[str, str, str]) -> tuple[str, str, str]:
    return a


def tuple_4(a: tuple[str, str, str, str]) -> tuple[str, str, str, str]:
    return a


def tuple_5(a: tuple[str, str, str, str, str]) -> tuple[str, str, str, str, str]:
    return a


def tuple_6(
    a: tuple[str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str]:
    return a


def tuple_7(
    a: tuple[str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str]:
    return a


def tuple_8(
    a: tuple[str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str]:
    return a


def tuple_9(
    a: tuple[str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str]:
    return a


def tuple_10(
    a: tuple[str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_11(
    a: tuple[str, str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_12(
    a: tuple[str, str, str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_13(
    a: tuple[str, str, str, str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_14(
    a: tuple[str, str, str, str, str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_15(
    a: tuple[str, str, str, str, str, str, str, str, str, str, str, str, str, str, str],
) -> tuple[str, str, str, str, str, str, str, str, str, str, str, str, str, str, str]:
    return a


def tuple_16(
    a: tuple[
        str, str, str, str, str, str, str, str, str, str, str, str, str, str, str, str
    ],
) -> tuple[
    str, str, str, str, str, str, str, str, str, str, str, str, str, str, str, str
]:
    return a


def tuple_17(
    a: tuple[
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
        str,
    ],
) -> tuple[
    str, str, str, str, str, str, str, str, str, str, str, str, str, str, str, str, str
]:
    return a


def named_elements(
    a: tuple[int, int, int],
) -> tuple[Annotated[int, "@X"], Annotated[int, "@Y"], Annotated[int, "@Z"]]:
    return a
