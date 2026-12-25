using System;

namespace Repositories
{
    /// <summary>Logo Cargill nền trắng nhúng sẵn để Excel luôn có logo khi publish Production.</summary>
    internal static class CmsExcelLogoData
    {
        public static byte[] PngBytes => Convert.FromBase64String(Base64);

        private const string Base64 =
            "iVBORw0KGgoAAAANSUhEUgAAANQAAABECAIAAAB22owMAAAX0UlEQVR4nO2deVxTx/bAx0iUAIJxASKLJCoIKQKtsqiYiMUVFQWsuFGeKO4QrYgbEeVTVFrR" +
            "R93w576VWp+CGzyjYF2AgBAEBUFkKRAWkU0SFOH+Pjjvzef2Xkii0FJ89/vxj2TOzLk3w7kzc86cufbCMAxQUHQHtG65KgUFZXwU3QllfBTdBmV8FN0GZXwU" +
            "3QZlfBTdBmV8FN0GZXwU3QZlfBTdhhro+aRKc+4XP0kue1b+phoV0mlqRtq6ZgONJxhbORh+0a03SPF5Gd8rWV1sfvLtgpQbLxKr5fWKK2vS1ScYW7mMGLvY" +
            "ckq/Php/1T1SKKFXj9vbLW2oEt47cTzjxie01VDru3aM23ZHL00640+4NYrP1/heyep23j8VkXq5k3r0NQfsnbRyseWULrovis/d+M5mxq2JDa9/J+sqhZNM" +
            "vvo/lwATHVZXKaT4DI2vWl7nc33P1dwHXa5ZvXefi3OErmaOXa6Z4nMwvszKfOcL6ysaa/68S5xwCfS2mv7n6afokcaX/arI8cxqvDOrSVcfzTJrwVpfvC4t" +
            "b3zdVRc6PXPLklFTu0obRY83vqdVBRPPrauS1cGvY1gj141xdzfnq6v1gSWVjTWigtQbLxIvPBV1/nKZy099MZjTeT0UPd74iurK7U76wtnWmT16J2+pvQG3" +
            "o8qy5qbzWbeD7h3vzFhopTtMsuzkJzen+EyM77W83v7kiryaEi0649C09SrGROTv34YlXgx9eK6p5d2nXffQ1PUrv3L9tLYUn4nxjT+96mFJlk5fTdHC8NGs" +
            "kR/VtqiufIPo4OWce59wXbYO6+WaqE9oSPGZJBYE3z/5sCQLABDn+ePHWh4AYKiO/q9uux55HRqlO+xj2xbUSUUFqR/biqIbRr6qqqqHDx8+fvy4pKREKpX2" +
            "69ePzWYPGzbMzs7O2tr603SmSnPGnFgOADg3e9vCLyaDznEkLXrD7Z9k79+q3sTH2uXYjAD0NT09XSAQ4Cvo6ur+8ssv8POtW7f27NmDl44aNeqf//yn0qsI" +
            "BIL169cbGRkprvb777/n5+dbWVkxmUxUmJiYyGQyR4786McSj1Qqff78ub29vbq6OlmanZ1dV1dnb29PKE9ISDAyMho27KOf6g7BPp7nz597eHgo0PnNN99U" +
            "VlZ+gmbzw4tAiOPyG3uxLqK4rmLBlWAQ4qjiP9NDnvjmoaGhhJ82bdo0JPX19SVIV69erfSWWlpajI2NW1palNZcsWIFAGDDhg2oRCaT0Wi0HTt2YJ3D399f" +
            "XV29ubm5Xam9vT2PxyMUvnjxAgAQGRmJdR0fPe1GRESYmZldunRJQZ2oqCgbG5vGxsaP0hzy4HR2dRGnP+vo9I2gizDS1j3vGpS36oL3qGmq1M99XYL/+vjx" +
            "Y0KFcePGKZCOHTtW+SVyc9lsNo2mvOeTk5PpdPrx48flcjm6Ymtrq4ODA+gc4eHhcrlcTa2dnKbm5ubHjx/b2dkRyocNG4Zh2LJly0DX8XHGFxQUtG7dOlVq" +
            "lpaWhoeHq665pqnh+4dnAQBdaHmI4UzDEzM3Vwpighy9LAYNVVy5ErebkpSU1JF5NTU1paamfoLxSSQS8oxGRiaTSSSSdevWNTY2njlzBn8/Y8aMAQCUl5f7" +
            "+vry+XxnZ+eoqP/4SdeuXdu7dy9SEhERAUURERFxcXGHDh1ycnJ69uzZjh077ty5g2HYiRMnpk+fzufzvb294diWnp7e3NyspqY2c+ZMPp/v7+9fX98W5L9x" +
            "4wacB27cuHH06NHDhw/z+XwnJ6fTp0/Da8nl8sDAQD6f7+rqmpKS8vPPP6P1SYeoPkg+evSI3NzT0zM+Pv7YsWP4dQlk0qRJqiu/kHUbhDj6XN+D/fk8ry4+" +
            "mha9/MZe/tm1vDNrCP+K6ypgtaKiIvLvbWhogNJ794gOta6uripX37Rp08WLF5VWg/oTEhIWL15sbm4OCz08PMzMzODfQltb297eXigUent7AwB++eUXDMPG" +
            "fwBWlsvlNBpt69atMpmsd+/eJiYmTCaTx+OJxeK2RI2zZ8PDwzU0NEJCQq5fv87lckeMGIFh2IEDBwAAWlpaAoEAag4ICMAwbMKECXZ2dvCDmpqahYVFUFCQ" +
            "ra0tHI/r6+vNzc319PQCAwOXLl2qq6vLYrG2b9+u+Dd+hPFZWFgQunvevHlIGhkZSZCamJiorhzDsGpZXf3bRuxvA3lpweVykTQsLIwgdXFxUUUtj8fLzs5W" +
            "Wg26Mq9fvxaJ2vZv4EA1dOjQJUuWtLS0mJqazpgx4+3btxiGtba2GhgYzJ49u6WlhcFgfPfdd1BDQkICACAmJub+/ftwLIBPzrFjxwAAeXl5c+fOHTt2LKws" +
            "kUiEQuHbt28XLFhAo9FSU1OhZnV1dR8fH6jZz8/v/fv3GhoalpaWTU1NGIZduXIFACASibZu3aqlpVVaWgq1rV27Fo6Rin+jqpnMV65cefbsGb6EwWDgPTtd" +
            "XV0VVWVmZkokkvz8fPhVQ0PD2dnZxsZmAENbRQ0AgIyMjKSkJB0dnfnz56PCxsbGCxculJaWQsdz7ty5oBMkJycTSuCDroq0I1pbWwsKCkxNTVW5uqmpKZPJ" +
            "nDRpEpfL3b9/P5fLLSoqsre3j4mJyc3NjYyM7NOnbaexV69eLBaroaEhIyNDLpejOT0xMREA4ODgcOrUKQDAqVOntLS04Nw9aNCg4cOH+/j4TJ8+vXfv3tbW" +
            "1osWLdq6dSudTk9MTJw9e/ZXX30FZ/ampiYbGxukOTMzUyaTbdu2rW/fvgCAwsJC2NXz58/39PQcMmQIvPTQoW1rG/LCkYgqDyv0gAgNV6xYga8Anyc848aN" +
            "w1doaGhYs2aNjo5Ou7cxYsSI06dP4+vPmTOHUAeO/y9fvvz666/xJZDvvvsOdi7C2dlZLpeT58fw8HDY5NtvvyWI/Pz8kEIej0eQHj58GElh/+KJjY1V2o3Z" +
            "2dlTpkxRpcP19fWXLFmC79uQkBAAQFpamlAoBADU1dVBqVwu19DQ2LZt29GjRwEAZWVlsHzatGkcDgfDMDc3NzhZQ7hc7owZM+Dnp0+fXr16VSAQ0Ol0gUBQ" +
            "VVUFANi3bx+UXr7clrebkpJy6NChtjhoQcHhw4cBACUlJbDCvHnzOBzO77//jm+FYdj8+fPhJK4YlYzv+fPnZHOBEwFi8+bNhAr/+Mc/kPTly5fkWZvMTz/9" +
            "hJq4uhJ3uqKioiQSyeDBg1FJdHR0R4YCiYyMJITi4KACW5mbmxNE58+fRzegqalJkMLJCMOwyspK8rWqq6uV9uTJkyc3bdqktFpxcTHe1mUy2YABA9TU1BgM" +
            "RnNzMzSynJwcKF2/fn2vXr3y8/NXrlxJp9NbW1sxDEtNTaXRaAsXLsQwzMDAwMvLC1auq6uj0Wi7du26fPkyj8dD0RZra2t3d/fo6GgAwMOHD2Hhxo0b6XT6" +
            "u3fvlixZMmjQIAzDvLy8hgwZgu7T2NjY09OzsbFRTU1t3bp1sFAkEtFotMWLF3eN8QUHBxM6WlNTk1DHzc2NUAf1XW5u7qBBg4AK6OvrI4Vw5MeTnp5uYmKC" +
            "LykvL4djXkcKZ82aRTBiBoMB9dfW1pLr5+fnQylhjQFB93bz5k2CiM1mq9KTvr6+V65cUVot6oOLmpaWhkoCAwPRZFJbWzt8+HBDQ8OgoKBFixYBAA4cOICW" +
            "oePHjxcIBHBgPnDgABzMDh06BPXcvn0bAHD79m3odri7u0OXRU1N7c6dO5s3b4bWBis7Ojo6ODhgGGZqajp79mwMw0aOHOnq6gqlUPP+/fsxDFuzZg0AYPny" +
            "5S4uLvChPXjwYNcY3xdfEI8eOjk5YSozYcIEfFsrK6u7d+/W1tZevnyZPLqg2YQsmjz5D3se0AdMSUkBHwOfz8f/GTpyV8+ebYv74Bk9ejSS7tq1iyD18PBQ" +
            "pSvs7OykUqnSavHx8UKhEB+ILisrEwqFMTEx8GtOTs6sWbOcnZ2DgoLS09NhoUwm8/f35/F4AQEBL1++FAqF+R8QCoWFhYWwTlJSklAorK+vxzDs4sWLU6dO" +
            "5fF4rq6uiYmJsCQiIgJddM+ePdHR0S0tLUKhUCQSYRiGPsDZTCgUvnjxAromJ06cmDFjhpeXF3Q9nzx50gXG9+rVK/KfUKkXjSAsuZhM5qtXr5B0+nRiCjHs" +
            "l6ystu1dxSxatKjdxSibzU5LS3v16hUcLQgIBAJ46e+//54ggg83xN/fnyD19fVVsCTYvXu30q6QyWQfGwHoEfj7+yMHQCaTOTk5odhQZ71dOD4TUO7I/Jcn" +
            "T57gF2STJ08eOHAg+lpT84f8eD09vX79+nV0UTiwe3t7czgcXV3d8vLyx48fk+PAv/76q42NDQAgNDR09+7dBCmM0La7P4H/UeQBFTVs19XFSzsiIyPDysoK" +
            "fHZYWFgsX7782bNn48aNE4lEKSkpMTExKrVUap5BQUHkVhUV/4nEdgYYUsczdepUKFq5ciX5ordu3SJoIG+3EIJtDAbxfG5xcTEUEZaPbXk0cXEKGkokEigq" +
            "Kysj31tNTY3S33v48OHQ0FDscyQ9PT0kJEQoFO7bty83N1fFVsqNjzwzGhkZdfpusbi4OA6H09FsTh5Z165dS1ZiYGBAqIZWRTAGQZDq6ekpcFeRAZEHRbyD" +
            "BQMQeFScZby8vMjPz/8yyqdd8gRE9kNV5LfffktLS3v27FliYmK7qzo0eWVkZBBE7u7uhJLi4mIYT8Yzfvx49BnGn9q9c/K8aWZm1r9/f/j54cOHBCl+L58s" +
            "xWcbKCApKYm8DPhfRonxlZSUQI+6M8aXnp5+5MiRS5cuEVZ4ZEaPHg3rNzU14csZDAbBZUYRfDyWlpb4LWayfaNNCPI+Nd68yKaJH4kVSztCLpe/e/dOX19f" +
            "ac3/HZQYX05ODrnwyy+/xH8tLy8/cuQIvkRLSwvG3mpraxctWnTjBvG9Ko6Ojmw2OzExMS8vDxXq6+uzWKx2vY12k4jI1aDtIsjDJ8o6Ibsp+EuQp1285vT0" +
            "9E/zNlTZf2tpabl//z6HwzE2Ni4oKPD29t62bRva0fkriYmJ2bdvX1RUlJ6eHr48Li4uNDT07NmzSpNhlaN4ViZYFQTtrkBQwg8hllZdXc3lEo+c7dy5EwZT" +
            "MAwjpNHOmjULli9dupTQauvWreR7mzqVeNIWxloR5L8ZurSGBvFdVZmZmVDU0NBA/snITSGPpurq6qqsb8LDw1XxNjI+PDAXLlxAHZuVlYV1B76+vtra2uRy" +
            "Pz8/BoOhSjKsUpSMfHDnGI+2tjZhmQ+TJvA4Ora9gGLLli1Pnz7Fl1+7ds3FxQV+TktLI8ytaHQhrzLbndeys7MJJfgM79raWpgPgjA3N4dxHIlEIpP94Z0v" +
            "WlpaKJBOztLT1dVFTzn53lQ8M5CUlAQzkxXz+MOgC7tCLBYzGAzyA9wlZGZmVldXGxoaDh8+nCB69OjRyJEjxWJxu90uFotHjx6tSjKschTb5uLFiwn1rays" +
            "CHXYbDahTkJCAnl5R9hpjoiIIFS4efMmjFKSbxLl6uAhV7t79y6Swg1QPJ6enh1lf02cOBE1xCdjksM3q1atIkjRnqZizM3NZTKZ4jpOTk50Oh0AYGhoGBwc" +
            "bGdnN2LEiEmTJsELTZ8+HVY7duyYoaFhWyYwjTZv3jy82oKCAgDAzz//DL9C9wumGlRVVWlpafn5+VVUVMyaNQvq7N27N9pPZ7PZq1atmjdvHrQ/mAuIYdjB" +
            "gwfh7ujgwYPPnz+vrq6OsrY6iRLjmz17NqGvv/76a3wF8jQEwxnkZLhvv/1W8ZxYVVWFYdiDBw8UbPj+4dZJoG2Guro6chgPpV34+PgQRBs3bkRqyW71zp07" +
            "kZSwrIRZmUp7ubKyUpVwTGJioomJyYQJE+Lj44uKiuh0ep8+fbZs2RIfHw9zfIqLiy9cuAAzMN6/fy+RSPr3779582akobm5GQDw448/wj06eIcwBcHPz69f" +
            "v36VlZU2NjZ0Ov327dutra0BAW2npe7duwf3sVgsVlBQUHx8/G+//QbzNqB3NXHiRJFIdOzYMW3ttrS3S5cuYX+B8ZH3kWA6K8LLy4tQAa5sFCe5kH2FoUOH" +
            "QtG+ffsIInd39/ZvnYS6unpAQMDmzZvhwEBALBbDhuRtBnxqseJcKbLa58+fK+3lW7duobwSBbx79w6dD4JdhIYluBkolUr19PQWLFiAmnh4eKDUZXT/8MwR" +
            "j8cTCAR9+/YVi8WFhYVqamphYWEwtR1lA1VXt71IeMeOHTBVAm3swiMQlZWVM2fOZLFYjY3/SfJdvXo1zK3C/gLja/fASF5eHpTCRFY8Q4YMefPmDczoIoiY" +
            "TGZBQYFMJrt79y454jBnzhyo85tvviGIwsLC2r03MzMz0AG6urrkQ4Gw1Zs3b8j14e44hmHl5eUKcqXIwR0dHR1Vejk0NBSfC9gRiR/0w+UHXJYgR8fNzc3Y" +
            "2Ljd4MPkyZPxSng83oIFC+DQlZWVxWQy79y54+XlZWJi0tTUtHDhQh0dHeQuwN+7e/fuHTt24B0yT09PIyOjiooKAEBgYCBSLhAIVDwtoApKlo3kfBYYWeDz" +
            "+XZ2duR8z/DwcJiNAsd/PDU1NWw2W0NDw8nJifw3RqMROQhCiOwgyKMyRF1d/dq1a4RCtHYmR+kGDhyIPBXykMzhcAYMGNCRtwFn4bq6utjY2Li4uHfv2n9T" +
            "R1JSkip+ScoH/TBknZycPGjQIOToJCcn29raSqVS6OHh/4RxcXF4JSYmJlKpNCwszM3NjcvlamtrZ2ZmnjlzJjQ0tG/fvhUVFcOHD0fuwvXr1wEAU6ZMEYvF" +
            "XC4XOmSwH2xtbeGfCXkkGIbFxsaqEjBSESXGN3PmTHJhbW3tvXv3yH+nH374AS5XYWp1Rzo5HM7OnTsJhTCzvKKignxsh7zMggQFBVlaWhIKmUxmTEwMnU4n" +
            "uNLI+MgxPHxvkl1dfNZMR9J///vfDQ0Nra2tsbGxnUkpSEtLGzhwIAwDicViFJWsqqoqKSmxs7ODgz3y4sPCwlgsFmEjx8TEJCcn5+bNm7CTdXR09u7dO2bM" +
            "GDgXmZub5+bmlpS0nRCVSqVCoZDP51tbWz948AB1UX19fX5+vq2tLYfDodPp8CxIQ0PD6tWrs7OzVc8p6azxsdlskUhE3mUnMHjw4KtXr27YsAGVLF26lJDU" +
            "DrGwsLh+/Tp58QT9KbJBjxw5Ei5yyWhoaDx69CgwMJD3gYkTJwYHB2dlZTk7O5P1oC4jR57xvUmeWFWRMhiMmpoaeKKbfJ/l5eV6enpK+xAA0KdPn+rqajqd" +
            "LhKJcnNz0aXhbGBra8tiscLDw4ODg21tbel0esAHCMFeOPK5u7vD1PF+/fqVlZXt378fSrdv3z506NBRo0bx+Xwul8tkMs+dO1dYWFhfX48eM7j9Y2trq6Wl" +
            "9cMPP5w7d27UqFEGBgaZmZkqRtS78nUZGRkZERERV69ehetTPJaWlks/QDa1nJwcf39/OCmw2Wx7e3u3D8AUfEJ0cMGCBaampmKxmJAkPGzYMHK4Ryk+Pj7H" +
            "jx/HlyQkJMDMrnPnzhGyaWbMmIE6NDIykpC04uHhgSJte/fuJUSCli1bZmBgcOXKFUNDw9raWhqNhiIjiPr6+pKSElVOEYD/vsjCysoqIyODy+XCMwOlpaV5" +
            "eXljx46FJ4YKCwuvXbvW2Ng4d+5c8lmk6urqzMxM1PbJkycymQw/fre0tIhEouzsbEdHxy+//LJXr161tbUSicTa2hrubpeVleXm5jo4OMBTQtnZ2dHR0RwO" +
            "Z+rUqWlpaXZ2dqo8SF3/rpa0tDR4hBhiYWGh+qG1vxIOhwMjXoiGhoZ2R+KuIiUlRVNTU0ULo/j7viJNFbZs2YJPDhgwYMC//vUv+DklJYWwKHZxcSG7IBTd" +
            "Tk/9H4gkEgkhQT8vL2/EiBGNjY0wFoVn06ZNf+3dUfTM9/OpCHmDxNTU1MHBwczMjBAQWb58OT7Jj+LvQ0+ddt+8ecPlcuH5VgV4eHgof10NRTfRU0c+LS2t" +
            "pKQkeGq1XczMzE6cOEFZ3t+ZnjryIaRSaVRU1JMnT4qKiuD7bPh8vouLy5+UiUTRhfR446PoufTUaZfiM4AyPopugzI+im6DMj6KboMyPopugzI+im6DMj6K" +
            "boMyPopugzI+CtBd/D9MniNESx7/GAAAAABJRU5ErkJggg==";
    }
}
