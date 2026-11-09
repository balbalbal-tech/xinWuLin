  7b2544:	55                   	push   rbp
  7b2545:	48 89 e5             	mov    rbp,rsp
  7b2548:	53                   	push   rbx
  7b2549:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  7b2550:	48 89 bd 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdi
  7b2557:	89 b5 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],esi
  7b255d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2564:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2568:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b256e:	48 98                	cdqe
  7b2570:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2577:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b257b:	8b 50 68             	mov    edx,DWORD PTR [rax+0x68]
  7b257e:	48 8b 05 43 bf 6d 01 	mov    rax,QWORD PTR [rip+0x16dbf43]        # 1e8e4c8
  7b2585:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  7b258c:	89 d6                	mov    esi,edx
  7b258e:	48 89 c7             	mov    rdi,rax
  7b2591:	e8 ea 18 d4 ff       	call   4f3e80
  7b2596:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  7b259a:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  7b259f:	0f 84 00 05 00 00    	je     7b2aa5
  7b25a5:	c6 85 40 ff ff ff 2c 	mov    BYTE PTR [rbp-0xc0],0x2c
  7b25ac:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b25b3:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b25b7:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b25bd:	48 98                	cdqe
  7b25bf:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b25c6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b25ca:	8b 00                	mov    eax,DWORD PTR [rax]
  7b25cc:	89 85 46 ff ff ff    	mov    DWORD PTR [rbp-0xba],eax
  7b25d2:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b25d9:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b25dd:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b25e3:	48 98                	cdqe
  7b25e5:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b25ec:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b25f0:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  7b25f3:	89 85 4a ff ff ff    	mov    DWORD PTR [rbp-0xb6],eax
  7b25f9:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2600:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2604:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b260a:	48 98                	cdqe
  7b260c:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2613:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2617:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  7b261a:	88 85 5e ff ff ff    	mov    BYTE PTR [rbp-0xa2],al
  7b2620:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2627:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b262b:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b2631:	48 98                	cdqe
  7b2633:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b263a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b263e:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  7b2641:	88 85 45 ff ff ff    	mov    BYTE PTR [rbp-0xbb],al
  7b2647:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b264e:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2652:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b2658:	48 98                	cdqe
  7b265a:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2661:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2665:	44 8b 40 28          	mov    r8d,DWORD PTR [rax+0x28]
  7b2669:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2670:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2674:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b267a:	48 98                	cdqe
  7b267c:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2683:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2687:	8b 70 24             	mov    esi,DWORD PTR [rax+0x24]
  7b268a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2691:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2695:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b269b:	48 98                	cdqe
  7b269d:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b26a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b26a8:	8b 48 20             	mov    ecx,DWORD PTR [rax+0x20]
  7b26ab:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b26b2:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b26b6:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b26bc:	48 98                	cdqe
  7b26be:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b26c5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b26c9:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  7b26cc:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b26d3:	48 8b 58 28          	mov    rbx,QWORD PTR [rax+0x28]
  7b26d7:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b26dd:	48 98                	cdqe
  7b26df:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b26e6:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  7b26ea:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7b26ed:	48 8b 1d 74 b8 6d 01 	mov    rbx,QWORD PTR [rip+0x16db874]        # 1e8df68
  7b26f4:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  7b26f7:	48 8b 9d 38 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xc8]
  7b26fe:	4c 8b 4b 28          	mov    r9,QWORD PTR [rbx+0x28]
  7b2702:	8b 9d 34 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xcc]
  7b2708:	48 63 db             	movsxd rbx,ebx
  7b270b:	48 69 db f4 00 00 00 	imul   rbx,rbx,0xf4
  7b2712:	49 8d 1c 19          	lea    rbx,[r9+rbx*1]
  7b2716:	8b 5b 14             	mov    ebx,DWORD PTR [rbx+0x14]
  7b2719:	48 63 db             	movsxd rbx,ebx
  7b271c:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  7b2723:	48 01 df             	add    rdi,rbx
  7b2726:	48 8d 5d d8          	lea    rbx,[rbp-0x28]
  7b272a:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  7b272f:	48 8d 5d dc          	lea    rbx,[rbp-0x24]
  7b2733:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  7b2737:	45 89 c1             	mov    r9d,r8d
  7b273a:	41 89 f0             	mov    r8d,esi
  7b273d:	89 c6                	mov    esi,eax
  7b273f:	e8 8c 72 f2 ff       	call   6d99d0
  7b2744:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  7b2747:	89 85 4e ff ff ff    	mov    DWORD PTR [rbp-0xb2],eax
  7b274d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  7b2750:	89 85 52 ff ff ff    	mov    DWORD PTR [rbp-0xae],eax
  7b2756:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b275d:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2761:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b2767:	48 98                	cdqe
  7b2769:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2770:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2774:	8b 40 6c             	mov    eax,DWORD PTR [rax+0x6c]
  7b2777:	89 85 56 ff ff ff    	mov    DWORD PTR [rbp-0xaa],eax
  7b277d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b2781:	48 89 c7             	mov    rdi,rax
  7b2784:	e8 c7 a7 f9 ff       	call   74cf50
  7b2789:	89 c3                	mov    ebx,eax
  7b278b:	c1 e3 18             	shl    ebx,0x18
  7b278e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b2792:	48 89 c7             	mov    rdi,rax
  7b2795:	e8 ec a7 f9 ff       	call   74cf86
  7b279a:	c1 e0 10             	shl    eax,0x10
  7b279d:	01 c3                	add    ebx,eax
  7b279f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b27a3:	48 89 c7             	mov    rdi,rax
  7b27a6:	e8 13 a8 f9 ff       	call   74cfbe
  7b27ab:	8d 04 03             	lea    eax,[rbx+rax*1]
  7b27ae:	89 85 5a ff ff ff    	mov    DWORD PTR [rbp-0xa6],eax
  7b27b4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b27b8:	48 89 c7             	mov    rdi,rax
  7b27bb:	e8 90 a7 f9 ff       	call   74cf50
  7b27c0:	83 f8 02             	cmp    eax,0x2
  7b27c3:	75 28                	jne    7b27ed
  7b27c5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b27c9:	48 89 c7             	mov    rdi,rax
  7b27cc:	e8 b5 a7 f9 ff       	call   74cf86
  7b27d1:	83 f8 13             	cmp    eax,0x13
  7b27d4:	75 17                	jne    7b27ed
  7b27d6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7b27da:	0f b7 80 5a 05 00 00 	movzx  eax,WORD PTR [rax+0x55a]
  7b27e1:	66 85 c0             	test   ax,ax
  7b27e4:	74 07                	je     7b27ed
  7b27e6:	b8 01 00 00 00       	mov    eax,0x1
  7b27eb:	eb 05                	jmp    7b27f2
  7b27ed:	b8 00 00 00 00       	mov    eax,0x0
  7b27f2:	84 c0                	test   al,al
  7b27f4:	74 09                	je     7b27ff
  7b27f6:	c6 85 5f ff ff ff 01 	mov    BYTE PTR [rbp-0xa1],0x1
  7b27fd:	eb 27                	jmp    7b2826
  7b27ff:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2806:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b280a:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b2810:	48 98                	cdqe
  7b2812:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2819:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b281d:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  7b2820:	88 85 5f ff ff ff    	mov    BYTE PTR [rbp-0xa1],al
  7b2826:	c6 85 60 ff ff ff 00 	mov    BYTE PTR [rbp-0xa0],0x0
  7b282d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2834:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2838:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b283e:	48 98                	cdqe
  7b2840:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2847:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b284b:	48 8d 50 40          	lea    rdx,[rax+0x40]
  7b284f:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  7b2856:	48 83 c0 21          	add    rax,0x21
  7b285a:	48 89 d6             	mov    rsi,rdx
  7b285d:	48 89 c7             	mov    rdi,rax
  7b2860:	e8 83 8b c9 ff       	call   44b3e8
  7b2865:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  7b286c:	48 83 c0 21          	add    rax,0x21
  7b2870:	48 89 c7             	mov    rdi,rax
  7b2873:	e8 60 8b c9 ff       	call   44b3d8
  7b2878:	83 c0 20             	add    eax,0x20
  7b287b:	89 85 41 ff ff ff    	mov    DWORD PTR [rbp-0xbf],eax
  7b2881:	c7 45 90 00 00 00 00 	mov    DWORD PTR [rbp-0x70],0x0
  7b2888:	c7 45 94 20 00 00 00 	mov    DWORD PTR [rbp-0x6c],0x20
  7b288f:	c7 45 98 f0 ff ff ff 	mov    DWORD PTR [rbp-0x68],0xfffffff0
  7b2896:	c7 45 9c 20 00 00 00 	mov    DWORD PTR [rbp-0x64],0x20
  7b289d:	c7 45 a0 f0 ff ff ff 	mov    DWORD PTR [rbp-0x60],0xfffffff0
  7b28a4:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  7b28ab:	c7 45 a8 f0 ff ff ff 	mov    DWORD PTR [rbp-0x58],0xfffffff0
  7b28b2:	c7 45 ac e0 ff ff ff 	mov    DWORD PTR [rbp-0x54],0xffffffe0
  7b28b9:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  7b28c0:	c7 45 b4 e0 ff ff ff 	mov    DWORD PTR [rbp-0x4c],0xffffffe0
  7b28c7:	c7 45 b8 10 00 00 00 	mov    DWORD PTR [rbp-0x48],0x10
  7b28ce:	c7 45 bc e0 ff ff ff 	mov    DWORD PTR [rbp-0x44],0xffffffe0
  7b28d5:	c7 45 c0 10 00 00 00 	mov    DWORD PTR [rbp-0x40],0x10
  7b28dc:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  7b28e3:	c7 45 c8 10 00 00 00 	mov    DWORD PTR [rbp-0x38],0x10
  7b28ea:	c7 45 cc 20 00 00 00 	mov    DWORD PTR [rbp-0x34],0x20
  7b28f1:	c7 45 d4 64 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x64
  7b28f8:	8b 85 41 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbf]
  7b28fe:	8d 70 01             	lea    esi,[rax+0x1]
  7b2901:	48 8b 05 60 b6 6d 01 	mov    rax,QWORD PTR [rip+0x16db660]        # 1e8df68
  7b2908:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7b290b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2912:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b2916:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b291c:	48 98                	cdqe
  7b291e:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2925:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b2929:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7b292c:	48 98                	cdqe
  7b292e:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7b2935:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2939:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7b293d:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2944:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b2948:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b294e:	48 98                	cdqe
  7b2950:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2957:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b295b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7b295e:	48 98                	cdqe
  7b2960:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7b2967:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  7b296b:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  7b296f:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  7b2976:	41 b8 00 00 00 00    	mov    r8d,0x0
  7b297c:	48 89 d1             	mov    rcx,rdx
  7b297f:	89 f2                	mov    edx,esi
  7b2981:	48 89 c6             	mov    rsi,rax
  7b2984:	48 89 df             	mov    rdi,rbx
  7b2987:	e8 ec ea f1 ff       	call   6d1478
  7b298c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  7b2993:	e9 fe 00 00 00       	jmp    7b2a96
  7b2998:	48 8b 05 c9 b5 6d 01 	mov    rax,QWORD PTR [rip+0x16db5c9]        # 1e8df68
  7b299f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7b29a2:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b29a9:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b29ad:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b29b3:	48 98                	cdqe
  7b29b5:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b29bc:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b29c0:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7b29c3:	48 98                	cdqe
  7b29c5:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7b29cc:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b29d0:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7b29d4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b29db:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b29df:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b29e5:	48 98                	cdqe
  7b29e7:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b29ee:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b29f2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7b29f5:	48 98                	cdqe
  7b29f7:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7b29fe:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2a02:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  7b2a05:	48 63 d2             	movsxd rdx,edx
  7b2a08:	48 83 c2 48          	add    rdx,0x48
  7b2a0c:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  7b2a10:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  7b2a13:	83 7d ec ff          	cmp    DWORD PTR [rbp-0x14],0xffffffff
  7b2a17:	74 78                	je     7b2a91
  7b2a19:	8b 85 41 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbf]
  7b2a1f:	8d 70 01             	lea    esi,[rax+0x1]
  7b2a22:	48 8b 05 3f b5 6d 01 	mov    rax,QWORD PTR [rip+0x16db53f]        # 1e8df68
  7b2a29:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7b2a2c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  7b2a33:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b2a37:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  7b2a3d:	48 98                	cdqe
  7b2a3f:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2a46:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b2a4a:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7b2a4d:	48 98                	cdqe
  7b2a4f:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7b2a56:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2a5a:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7b2a5e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b2a61:	48 98                	cdqe
  7b2a63:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7b2a6a:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  7b2a6e:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  7b2a72:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  7b2a79:	41 b8 00 00 00 00    	mov    r8d,0x0
  7b2a7f:	48 89 d1             	mov    rcx,rdx
  7b2a82:	89 f2                	mov    edx,esi
  7b2a84:	48 89 c6             	mov    rsi,rax
  7b2a87:	48 89 df             	mov    rdi,rbx
  7b2a8a:	e8 e9 e9 f1 ff       	call   6d1478
  7b2a8f:	eb 01                	jmp    7b2a92
  7b2a91:	90                   	nop
  7b2a92:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  7b2a96:	83 7d e8 07          	cmp    DWORD PTR [rbp-0x18],0x7
  7b2a9a:	0f 9e c0             	setle  al
  7b2a9d:	84 c0                	test   al,al
  7b2a9f:	0f 85 f3 fe ff ff    	jne    7b2998
  7b2aa5:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  7b2aac:	5b                   	pop    rbx
  7b2aad:	c9                   	leave
  7b2aae:	c3                   	ret
